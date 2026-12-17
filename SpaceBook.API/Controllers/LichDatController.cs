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
}
