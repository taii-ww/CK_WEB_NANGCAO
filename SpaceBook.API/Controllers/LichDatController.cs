using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/lichdat")]
[Authorize]
public class LichDatController : ControllerBase
{
    private readonly AppDbContext _context;
    public LichDatController(AppDbContext context) => _context = context;

    private int? CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) && id > 0 ? id : null;

    private IQueryable<LichDatCaNhanDto> PersonalBookings(int maNd) =>
        _context.TbLichdats.AsNoTracking().Where(x => x.MaNd == maNd).Select(x => new LichDatCaNhanDto
        {
            MaLich = x.MaLich, MaPhong = x.MaPhong, TenPhong = x.MaPhongNavigation.TenPhong,
            KyHieu = x.MaPhongNavigation.KyHieu, MaToa = x.MaPhongNavigation.MaToa,
            TenToa = x.MaPhongNavigation.MaToaNavigation.TenToa,
            ThoiGianBatDau = x.ThoiGianBatDau, ThoiGianKetThuc = x.ThoiGianKetThuc,
            SoNguoi = x.SoNguoi, MucDich = x.MucDich, GhiChu = x.GhiChu,
            TrangThai = x.TrangThai == "DaDuyet" && x.ThoiGianKetThuc <= DateTime.Now ? "HoanThanh" : x.TrangThai,
            LyDoTuChoi = x.LyDoTuChoi, NgayTao = x.NgayTao
        });

    [HttpGet("mine")]
    public async Task<IActionResult> Mine([FromQuery] string? search, [FromQuery] int? maToa,
        [FromQuery] string? trangThai, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (CurrentUserId is not int maNd) return Unauthorized();
        if (page < 1 || pageSize < 1 || pageSize > 100 || (long)(page - 1) * pageSize > int.MaxValue)
            return BadRequest(new { message = "Phân trang không hợp lệ." });
        var query = PersonalBookings(maNd);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.TenPhong.Contains(search) || x.KyHieu.Contains(search) || x.MaLich.ToString().Contains(search));
        }
        if (maToa.HasValue) query = query.Where(x => x.MaToa == maToa.Value);
        if (!string.IsNullOrWhiteSpace(trangThai)) query = query.Where(x => x.TrangThai == trangThai);
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.ThoiGianBatDau).ThenByDescending(x => x.MaLich)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { items, totalCount, page, pageSize });
    }

    [HttpGet("mine/{id:int}")]
    public async Task<IActionResult> MineDetail(int id)
    {
        if (CurrentUserId is not int maNd) return Unauthorized();
        var booking = await PersonalBookings(maNd).SingleOrDefaultAsync(x => x.MaLich == id);
        return booking == null ? NotFound() : Ok(booking);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        if (CurrentUserId is not int maNd) return Unauthorized();
        var affected = await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE dbo.tbLICHDAT SET TrangThai = 'Huy' WHERE MaLich = {id} AND MaND = {maNd} AND TrangThai IN ('ChoDuyet', 'DaDuyet') AND ThoiGianBatDau > GETDATE()");
        if (affected > 0) return NoContent();
        return await _context.TbLichdats.AnyAsync(x => x.MaLich == id && x.MaNd == maNd)
            ? Conflict(new { message = "Lịch không thể hủy ở trạng thái hoặc thời điểm hiện tại." }) : NotFound();
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> Calendar([FromQuery] DateTime? start, [FromQuery] DateTime? end, [FromQuery] int? maToa)
    {
        if (CurrentUserId is not int maNd) return Unauthorized();
        if (!start.HasValue || !end.HasValue || start.Value.Kind != DateTimeKind.Unspecified ||
            end.Value.Kind != DateTimeKind.Unspecified || start >= end)
            return BadRequest(new { message = "Khoảng thời gian không hợp lệ; sử dụng giờ địa phương không kèm múi giờ." });
        var query = PersonalBookings(maNd).Where(x => x.ThoiGianBatDau < end.Value && x.ThoiGianKetThuc > start.Value);
        if (maToa.HasValue) query = query.Where(x => x.MaToa == maToa.Value);
        var events = await query.OrderBy(x => x.ThoiGianBatDau).Select(x => new
        {
            x.MaLich, x.MaPhong, x.TenPhong, x.KyHieu, x.MaToa, x.TenToa,
            x.ThoiGianBatDau, x.ThoiGianKetThuc, x.TrangThai
        }).ToListAsync();
        return Ok(events);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LichDatCreateDto dto)
    {
        if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var maNd) || maNd <= 0)
            return Unauthorized();

        var start = dto.ThoiGianBatDau!.Value;
        var end = dto.ThoiGianKetThuc!.Value;
        if (start.Kind != DateTimeKind.Unspecified || end.Kind != DateTimeKind.Unspecified ||
            start.Ticks % TimeSpan.TicksPerSecond != 0 || end.Ticks % TimeSpan.TicksPerSecond != 0 ||
            start <= DateTime.Now || start >= end)
            return BadRequest(new { message = "Thời gian phải là giờ địa phương không kèm múi giờ, chính xác đến giây, bắt đầu trong tương lai và trước kết thúc." });

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        // Khóa cập nhật trên phòng tuần tự hóa các yêu cầu đặt cùng phòng trước khi kiểm tra lịch.
        var room = await _context.TbPhongs.FromSqlInterpolated($"SELECT * FROM dbo.tbPHONG WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = {dto.MaPhong}")
            .SingleOrDefaultAsync();
        if (room == null) return NotFound(new { message = "Không tìm thấy phòng." });
        if (room.TrangThai != "HoatDong") return BadRequest(new { message = "Phòng đang bảo trì." });
        if (dto.SoNguoi > room.SucChua) return BadRequest(new { message = "Số người vượt sức chứa phòng." });
        if (start <= DateTime.Now) return BadRequest(new { message = "Thời gian bắt đầu phải trong tương lai." });
        if (!await _context.TbNguoidungs.AnyAsync(x => x.MaNd == maNd && x.TrangThai == "HoatDong"))
            return Unauthorized();

        var conflict = await _context.TbLichdats.AnyAsync(x => x.MaPhong == dto.MaPhong &&
            (x.TrangThai == "ChoDuyet" || x.TrangThai == "DaDuyet") &&
            start < x.ThoiGianKetThuc && end > x.ThoiGianBatDau);
        if (conflict) return Conflict(new { message = "Phòng đã có lịch trong khoảng thời gian này." });

        var booking = new TbLichdat
        {
            MaPhong = dto.MaPhong, MaNd = maNd, ThoiGianBatDau = start, ThoiGianKetThuc = end,
            SoNguoi = dto.SoNguoi, MucDich = dto.MucDich.Trim(), GhiChu = dto.GhiChu,
            TrangThai = "ChoDuyet", NgayTao = DateTime.Now
        };
        _context.TbLichdats.Add(booking);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return StatusCode(201, new { maLich = booking.MaLich, maPhong = booking.MaPhong, maND = booking.MaNd,
            thoiGianBatDau = booking.ThoiGianBatDau, thoiGianKetThuc = booking.ThoiGianKetThuc,
            soNguoi = booking.SoNguoi, mucDich = booking.MucDich, ghiChu = booking.GhiChu,
            trangThai = booking.TrangThai, ngayTao = booking.NgayTao });
    }
}
