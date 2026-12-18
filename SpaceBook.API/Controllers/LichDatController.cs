using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LichDatController : ControllerBase
{
    private readonly AppDbContext _context;

    public LichDatController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LichDatCreateDto dto)
    {
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maNdClaim) || !int.TryParse(maNdClaim, out var maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản người đặt." });

        if (dto.ThoiGianBatDau >= dto.ThoiGianKetThuc)
            return BadRequest(new { message = "Thời gian bắt đầu phải nhỏ hơn thời gian kết thúc." });

        if (dto.ThoiGianBatDau <= DateTime.Now)
            return BadRequest(new { message = "Không thể đặt phòng vào thời gian trong quá khứ." });

        if (string.IsNullOrWhiteSpace(dto.MucDich))
            return BadRequest(new { message = "Mục đích sử dụng là bắt buộc." });

        // Áp dụng quy tắc từ tbCAIDAT (số ngày đặt trước tối đa, giờ mở/đóng cửa)
        var caiDat = await _context.TbCaidats.AsNoTracking().FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        if (caiDat != null)
        {
            if (dto.ThoiGianBatDau.Date > DateTime.Today.AddDays(caiDat.SoNgayDatTruocToiDa))
                return BadRequest(new { message = $"Chỉ được đặt phòng trước tối đa {caiDat.SoNgayDatTruocToiDa} ngày." });

            if (dto.ThoiGianBatDau.Date != dto.ThoiGianKetThuc.Date ||
                dto.ThoiGianBatDau.TimeOfDay < caiDat.GioMoCua ||
                dto.ThoiGianKetThuc.TimeOfDay > caiDat.GioDongCua)
            {
                return BadRequest(new { message = $"Thời gian đặt phòng phải nằm trong giờ hoạt động ({caiDat.GioMoCua:hh\\:mm} - {caiDat.GioDongCua:hh\\:mm}) trong cùng một ngày." });
            }
        }

        const int maxRetries = 2;
        for (int attempt = 0; attempt <= maxRetries; attempt++)
        {
            try
            {
                // Dùng Serializable transaction để SQL Server khóa phạm vi trên IX_Lich_Phong_ThoiGian,
                // ngăn hai giao dịch đồng thời cùng kiểm tra và đặt trùng khung giờ.
                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

                var phong = await _context.TbPhongs.FirstOrDefaultAsync(p => p.MaPhong == dto.MaPhong);
                if (phong == null)
                    return NotFound(new { message = "Không tìm thấy phòng được chọn." });

                if (phong.TrangThai != "HoatDong")
                    return BadRequest(new { message = "Phòng hiện đang bảo trì, không thể đặt lịch." });

                if (dto.SoNguoi > phong.SucChua)
                    return BadRequest(new { message = $"Số người tham gia ({dto.SoNguoi}) vượt quá sức chứa của phòng ({phong.SucChua} chỗ)." });

                var isConflict = await _context.TbLichdats.AnyAsync(l =>
                    l.MaPhong == dto.MaPhong &&
                    (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet") &&
                    dto.ThoiGianBatDau < l.ThoiGianKetThuc &&
                    dto.ThoiGianKetThuc > l.ThoiGianBatDau);

                if (isConflict)
                    return Conflict(new { message = "Khung giờ này đã có người đặt hoặc đang chờ duyệt. Vui lòng chọn khung giờ khác." });

                var now = DateTime.Now;
                var entity = new TbLichdat
                {
                    MaPhong = dto.MaPhong,
                    MaNd = maNd,
                    ThoiGianBatDau = dto.ThoiGianBatDau,
                    ThoiGianKetThuc = dto.ThoiGianKetThuc,
                    SoNguoi = dto.SoNguoi,
                    MucDich = dto.MucDich.Trim(),
                    GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim(),
                    TrangThai = "ChoDuyet",
                    LyDoTuChoi = null,
                    NgayTao = now
                };

                _context.TbLichdats.Add(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return StatusCode(StatusCodes.Status201Created, new LichDatResponseDto
                {
                    MaLich = entity.MaLich,
                    MaPhong = entity.MaPhong,
                    KyHieuPhong = phong.KyHieu,
                    TenPhong = phong.TenPhong,
                    MaND = entity.MaNd,
                    ThoiGianBatDau = entity.ThoiGianBatDau,
                    ThoiGianKetThuc = entity.ThoiGianKetThuc,
                    SoNguoi = entity.SoNguoi,
                    MucDich = entity.MucDich,
                    GhiChu = entity.GhiChu,
                    TrangThai = entity.TrangThai,
                    NgayTao = entity.NgayTao
                });
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 1205 && attempt < maxRetries)
            {
                // Deadlock (1205) khi hai request cạnh tranh cùng khóa phạm vi -> retry để kiểm tra lại trùng lịch
                _context.ChangeTracker.Clear();
                await Task.Delay(50 * (attempt + 1));
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 1205 && attempt < maxRetries)
            {
                _context.ChangeTracker.Clear();
                await Task.Delay(50 * (attempt + 1));
            }
        }

        return Conflict(new { message = "Phòng vừa được người khác đặt trong cùng thời điểm. Vui lòng thử lại." });
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        if (!TryGetCurrentUserId(out var maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản người dùng." });

        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "Tham số phân trang không hợp lệ (page >= 1, 1 <= pageSize <= 100)." });

        var query = _context.TbLichdats.AsNoTracking().Where(l => l.MaNd == maNd);
        var totalCount = await query.CountAsync();
        var soGioHuyTruoc = await GetCancelMinimumHoursAsync();
        var now = DateTime.Now;
        var minCancelDeadline = now.AddHours(soGioHuyTruoc);

        var items = await query
            .OrderByDescending(l => l.NgayTao)
            .ThenByDescending(l => l.MaLich)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new MyBookingDto
            {
                MaLich = l.MaLich,
                MaPhong = l.MaPhong,
                TenPhong = l.MaPhongNavigation.TenPhong,
                TenToa = l.MaPhongNavigation.MaToaNavigation.TenToa,
                KyHieu = l.MaPhongNavigation.KyHieu,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                SoNguoi = l.SoNguoi,
                MucDich = l.MucDich,
                GhiChu = l.GhiChu,
                TrangThai = l.TrangThai,
                CoTheHuy = (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet")
                           && l.ThoiGianBatDau > now
                           && l.ThoiGianBatDau >= minCancelDeadline
            })
            .ToListAsync();

        return Ok(new MyBookingsPageDto { Items = items, TotalCount = totalCount });
    }

    [HttpGet("mine/{id:int}")]
    public async Task<IActionResult> GetMineById(int id)
    {
        if (!TryGetCurrentUserId(out var maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản người dùng." });
        if (id <= 0)
            return NotFound(new { message = "Không tìm thấy lịch đặt phòng." });

        var soGioHuyTruoc = await GetCancelMinimumHoursAsync();
        var now = DateTime.Now;
        var minCancelDeadline = now.AddHours(soGioHuyTruoc);
        var item = await _context.TbLichdats
            .AsNoTracking()
            .Where(l => l.MaLich == id && l.MaNd == maNd)
            .Select(l => new MyBookingDto
            {
                MaLich = l.MaLich,
                MaPhong = l.MaPhong,
                TenPhong = l.MaPhongNavigation.TenPhong,
                TenToa = l.MaPhongNavigation.MaToaNavigation.TenToa,
                KyHieu = l.MaPhongNavigation.KyHieu,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                SoNguoi = l.SoNguoi,
                MucDich = l.MucDich,
                GhiChu = l.GhiChu,
                TrangThai = l.TrangThai,
                CoTheHuy = (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet")
                           && l.ThoiGianBatDau > now
                           && l.ThoiGianBatDau >= minCancelDeadline
            })
            .FirstOrDefaultAsync();

        return item == null
            ? NotFound(new { message = "Không tìm thấy lịch đặt phòng." })
            : Ok(item);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        if (!TryGetCurrentUserId(out var maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản người dùng." });
        if (id <= 0)
            return NotFound(new { message = "Không tìm thấy lịch đặt phòng." });

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var lich = await _context.TbLichdats
            .Include(l => l.MaPhongNavigation)
            .FirstOrDefaultAsync(l => l.MaLich == id && l.MaNd == maNd);
        if (lich == null)
            return NotFound(new { message = "Không tìm thấy lịch đặt phòng." });
        if (lich.TrangThai != "ChoDuyet" && lich.TrangThai != "DaDuyet")
            return Conflict(new { message = "Chỉ có thể hủy lịch đang chờ duyệt hoặc đã duyệt." });

        var now = DateTime.Now;
        if (lich.ThoiGianBatDau <= now)
            return Conflict(new { message = "Không thể hủy lịch đã bắt đầu hoặc đã kết thúc." });
        var soGioHuyTruoc = await GetCancelMinimumHoursAsync();
        if (lich.ThoiGianBatDau < now.AddHours(soGioHuyTruoc))
            return Conflict(new { message = $"Chỉ được hủy lịch trước thời gian bắt đầu tối thiểu {soGioHuyTruoc} giờ." });

        lich.TrangThai = "Huy";
        _context.TbThongbaos.Add(new TbThongbao
        {
            MaNd = maNd,
            MaLich = lich.MaLich,
            NoiDung = $"Lịch đặt phòng {lich.MaPhongNavigation.KyHieu} ngày {lich.ThoiGianBatDau:dd/MM/yyyy HH:mm} đã được hủy.",
            DaDoc = false,
            NgayTao = now
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { message = "Đã hủy lịch đặt phòng thành công." });
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendarEvents(
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end,
        [FromQuery] int? maToa)
    {
        if (!TryGetCurrentUserId(out var maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản người dùng." });
        if (!start.HasValue || !end.HasValue || start.Value == default || end.Value <= start.Value)
            return BadRequest(new { message = "Khoảng thời gian start và end không hợp lệ." });
        if (maToa.HasValue && maToa.Value <= 0)
            return BadRequest(new { message = "Mã tòa nhà không hợp lệ." });

        var query = _context.TbLichdats
            .AsNoTracking()
            .Where(l => l.MaNd == maNd
                        && (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet")
                        && l.ThoiGianBatDau < end.Value
                        && l.ThoiGianKetThuc > start.Value);

        if (maToa.HasValue)
            query = query.Where(l => l.MaPhongNavigation.MaToa == maToa.Value);

        var events = await query
            .OrderBy(l => l.ThoiGianBatDau)
            .ThenBy(l => l.MaLich)
            .Select(l => new CalendarEventDto
            {
                MaLich = l.MaLich,
                MaPhong = l.MaPhong,
                KyHieu = l.MaPhongNavigation.KyHieu,
                TenPhong = l.MaPhongNavigation.TenPhong,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                TrangThai = l.TrangThai
            })
            .ToListAsync();

        return Ok(events);
    }

    private bool TryGetCurrentUserId(out int maNd)
    {
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(maNdClaim, out maNd) && maNd > 0;
    }

    private async Task<int> GetCancelMinimumHoursAsync()
    {
        var caiDat = await _context.TbCaidats
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        return caiDat?.SoGioHuyTruoc ?? 2;
    }
}
