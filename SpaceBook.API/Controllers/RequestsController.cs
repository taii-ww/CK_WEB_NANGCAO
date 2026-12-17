using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class RequestsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RequestsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? trangThai,
        [FromQuery] string? search,
        [FromQuery] int? maToa,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = _context.TbLichdats
            .AsNoTracking()
            .Include(l => l.MaNdNavigation)
            .Include(l => l.MaPhongNavigation)
                .ThenInclude(p => p.MaToaNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            var status = trangThai.Trim();
            query = query.Where(l => l.TrangThai == status);
        }

        if (maToa.HasValue && maToa.Value > 0)
        {
            query = query.Where(l => l.MaPhongNavigation.MaToa == maToa.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            var normalizedIdText = keyword
                .Replace("#", "", StringComparison.OrdinalIgnoreCase)
                .Replace("BK", "", StringComparison.OrdinalIgnoreCase)
                .Trim();

            var hasNumericId = int.TryParse(normalizedIdText, out var parsedId);

            query = query.Where(l =>
                (hasNumericId && l.MaLich == parsedId) ||
                l.MaLich.ToString().Contains(keyword) ||
                l.MaNdNavigation.TenNd.Contains(keyword) ||
                l.MaNdNavigation.Email.Contains(keyword) ||
                l.MaPhongNavigation.KyHieu.Contains(keyword) ||
                l.MaPhongNavigation.TenPhong.Contains(keyword));
        }

        var totalCount = await query.CountAsync();
        var pendingCount = await _context.TbLichdats.AsNoTracking().CountAsync(l => l.TrangThai == "ChoDuyet");
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderByDescending(l => l.NgayTao)
            .ThenByDescending(l => l.MaLich)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new RequestListItemDto
            {
                MaLich = l.MaLich,
                MaPhong = l.MaPhong,
                KyHieuPhong = l.MaPhongNavigation.KyHieu,
                TenPhong = l.MaPhongNavigation.TenPhong,
                MaToa = l.MaPhongNavigation.MaToa,
                TenToa = l.MaPhongNavigation.MaToaNavigation.TenToa,
                MaND = l.MaNd,
                TenND = l.MaNdNavigation.TenNd,
                VaiTro = l.MaNdNavigation.VaiTro,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                SoNguoi = l.SoNguoi,
                MucDich = l.MucDich,
                TrangThai = l.TrangThai,
                NgayTao = l.NgayTao
            })
            .ToListAsync();

        return Ok(new PagedRequestsResponseDto
        {
            Items = items,
            TotalCount = totalCount,
            PendingCount = pendingCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] string? search,
        [FromQuery] string? hanhDong,
        [FromQuery] DateTime? ngay,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = _context.TbLichsuduyets
            .AsNoTracking()
            .Include(log => log.MaAdminNavigation)
            .Include(log => log.MaLichNavigation)
                .ThenInclude(l => l.MaPhongNavigation)
            .Include(log => log.MaLichNavigation)
                .ThenInclude(l => l.MaNdNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(hanhDong))
        {
            var action = hanhDong.Trim();
            query = query.Where(log => log.HanhDong == action);
        }

        if (ngay.HasValue)
        {
            var start = ngay.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(log => log.ThoiGianDuyet >= start && log.ThoiGianDuyet < end);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            var normalizedIdText = keyword
                .Replace("#", "", StringComparison.OrdinalIgnoreCase)
                .Replace("BK", "", StringComparison.OrdinalIgnoreCase)
                .Replace("LOG", "", StringComparison.OrdinalIgnoreCase)
                .Trim();

            var hasNumericId = int.TryParse(normalizedIdText, out var parsedId);

            query = query.Where(log =>
                (hasNumericId && (log.MaLich == parsedId || log.MaLog == parsedId)) ||
                log.MaLich.ToString().Contains(keyword) ||
                log.MaAdminNavigation.TenNd.Contains(keyword) ||
                log.MaAdminNavigation.Email.Contains(keyword) ||
                log.MaLichNavigation.MaNdNavigation.TenNd.Contains(keyword));
        }

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderByDescending(log => log.ThoiGianDuyet)
            .ThenByDescending(log => log.MaLog)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(log => new ApprovalHistoryItemDto
            {
                MaLog = log.MaLog,
                MaLich = log.MaLich,
                MaAdmin = log.MaAdmin,
                TenAdmin = log.MaAdminNavigation.TenNd,
                VaiTroAdmin = log.MaAdminNavigation.VaiTro,
                ThoiGianDuyet = log.ThoiGianDuyet,
                HanhDong = log.HanhDong,
                GhiChu = log.GhiChu,
                KyHieuPhong = log.MaLichNavigation.MaPhongNavigation.KyHieu,
                TenNguoiDat = log.MaLichNavigation.MaNdNavigation.TenNd
            })
            .ToListAsync();

        return Ok(new PagedApprovalHistoryResponseDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var lich = await _context.TbLichdats
            .AsNoTracking()
            .Include(l => l.MaNdNavigation)
            .Include(l => l.MaPhongNavigation)
                .ThenInclude(p => p.MaToaNavigation)
            .Include(l => l.MaPhongNavigation)
                .ThenInclude(p => p.MaLoaiNavigation)
            .Include(l => l.TbLichsuduyets)
                .ThenInclude(log => log.MaAdminNavigation)
            .FirstOrDefaultAsync(l => l.MaLich == id);

        if (lich == null)
            return NotFound(new { message = "Không tìm thấy yêu cầu đặt phòng." });

        var dayStart = lich.ThoiGianBatDau.Date;
        var dayEnd = dayStart.AddDays(1);

        var daySlots = await _context.TbLichdats
            .AsNoTracking()
            .Include(l => l.MaNdNavigation)
            .Where(l =>
                l.MaPhong == lich.MaPhong &&
                (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet") &&
                l.ThoiGianBatDau < dayEnd &&
                l.ThoiGianKetThuc > dayStart)
            .OrderBy(l => l.ThoiGianBatDau)
            .Select(l => new RoomDaySlotDto
            {
                MaLich = l.MaLich,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                TrangThai = l.TrangThai,
                TenND = l.MaNdNavigation.TenNd
            })
            .ToListAsync();

        var hasApprovedConflict = await _context.TbLichdats
            .AsNoTracking()
            .AnyAsync(l =>
                l.MaLich != lich.MaLich &&
                l.MaPhong == lich.MaPhong &&
                l.TrangThai == "DaDuyet" &&
                lich.ThoiGianBatDau < l.ThoiGianKetThuc &&
                lich.ThoiGianKetThuc > l.ThoiGianBatDau);

        var logs = lich.TbLichsuduyets
            .OrderBy(x => x.ThoiGianDuyet)
            .ThenBy(x => x.MaLog)
            .Select(x => new RequestHistoryLogDto
            {
                MaLog = x.MaLog,
                MaAdmin = x.MaAdmin,
                TenAdmin = x.MaAdminNavigation.TenNd,
                ThoiGianDuyet = x.ThoiGianDuyet,
                HanhDong = x.HanhDong,
                GhiChu = x.GhiChu
            })
            .ToList();

        return Ok(new RequestDetailDto
        {
            MaLich = lich.MaLich,
            MaPhong = lich.MaPhong,
            KyHieuPhong = lich.MaPhongNavigation.KyHieu,
            TenPhong = lich.MaPhongNavigation.TenPhong,
            TenLoaiPhong = lich.MaPhongNavigation.MaLoaiNavigation.TenLoai,
            MaToa = lich.MaPhongNavigation.MaToa,
            TenToa = lich.MaPhongNavigation.MaToaNavigation.TenToa,
            MaND = lich.MaNd,
            TenND = lich.MaNdNavigation.TenNd,
            Email = lich.MaNdNavigation.Email,
            VaiTro = lich.MaNdNavigation.VaiTro,
            ThoiGianBatDau = lich.ThoiGianBatDau,
            ThoiGianKetThuc = lich.ThoiGianKetThuc,
            SoNguoi = lich.SoNguoi,
            MucDich = lich.MucDich,
            GhiChu = lich.GhiChu,
            TrangThai = lich.TrangThai,
            LyDoTuChoi = lich.LyDoTuChoi,
            NgayTao = lich.NgayTao,
            CoTrungLichDaDuyet = hasApprovedConflict,
            LichTrongNgay = daySlots,
            LichSuDuyet = logs
        });
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id, [FromBody] ApproveRequestDto? dto)
    {
        var maAdminClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maAdminClaim) || !int.TryParse(maAdminClaim, out var maAdmin))
            return Unauthorized(new { message = "Không xác định được tài khoản xử lý." });
        //Ngăn chặn tình trạng 2 admin cùng phê duyệt 1 yêu cầu trong cùng 1 thời điểm, gây ra lỗi trùng lịch. Sử dụng transaction với IsolationLevel.Serializable để đảm bảo tính nhất quán dữ liệu.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var lich = await _context.TbLichdats
            .Include(l => l.MaPhongNavigation)
            .FirstOrDefaultAsync(l => l.MaLich == id);

        if (lich == null)
            return NotFound(new { message = "Không tìm thấy yêu cầu đặt phòng." });

        if (lich.TrangThai != "ChoDuyet")
            return BadRequest(new { message = $"Yêu cầu đang ở trạng thái '{lich.TrangThai}', không thể phê duyệt lại." });

        if (lich.MaPhongNavigation.TrangThai == "BaoTri")
            return BadRequest(new { message = "Phòng đang bảo trì, không thể phê duyệt yêu cầu." });
        //Trùng giờ
        var conflict = await _context.TbLichdats.AnyAsync(l =>
            l.MaLich != lich.MaLich &&
            l.MaPhong == lich.MaPhong &&
            l.TrangThai == "DaDuyet" &&
            lich.ThoiGianBatDau < l.ThoiGianKetThuc &&
            lich.ThoiGianKetThuc > l.ThoiGianBatDau);

        if (conflict)
            return Conflict(new { message = "Không thể phê duyệt vì đã có lịch được duyệt trùng khung giờ này." });

        var now = DateTime.Now;
        lich.TrangThai = "DaDuyet";
        lich.LyDoTuChoi = null;

        _context.TbLichsuduyets.Add(new TbLichsuduyet
        {
            MaLich = lich.MaLich,
            MaAdmin = maAdmin,
            ThoiGianDuyet = now,
            HanhDong = "Duyet",
            GhiChu = string.IsNullOrWhiteSpace(dto?.GhiChu) ? null : dto.GhiChu.Trim()
        });

        var caiDat = await _context.TbCaidats.AsNoTracking().FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        if (caiDat == null || caiDat.GuiThongBaoDuyet)
        {
            _context.TbThongbaos.Add(new TbThongbao
            {
                MaNd = lich.MaNd,
                MaLich = lich.MaLich,
                NoiDung = $"Yêu cầu đặt phòng {lich.MaPhongNavigation.KyHieu} ({lich.ThoiGianBatDau:dd/MM/yyyy HH:mm} - {lich.ThoiGianKetThuc:HH:mm}) đã được phê duyệt.",
                DaDoc = false,
                NgayTao = now
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(new { message = "Phê duyệt yêu cầu thành công." });
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectRequestDto dto)
    {
        //Bắt buộc phải có lý do từ chối, nếu không có thì trả về lỗi BadRequest
        if (dto == null || string.IsNullOrWhiteSpace(dto.LyDoTuChoi))
            return BadRequest(new { message = "Lý do từ chối là bắt buộc." });
        //Xác định vai trò người thực hiện
        var maAdminClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maAdminClaim) || !int.TryParse(maAdminClaim, out var maAdmin))
            return Unauthorized(new { message = "Không xác định được tài khoản xử lý." });

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var lich = await _context.TbLichdats
            .Include(l => l.MaPhongNavigation)
            .FirstOrDefaultAsync(l => l.MaLich == id);

        if (lich == null)
            return NotFound(new { message = "Không tìm thấy yêu cầu đặt phòng." });
        //Yêu cầu chỉ có thể từ chối khi đang ở trạng thái "ChoDuyet", nếu không thì trả về lỗi BadRequest
        if (lich.TrangThai != "ChoDuyet")
            return BadRequest(new { message = $"Yêu cầu đang ở trạng thái '{lich.TrangThai}', không thể từ chối lại." });

        var reason = dto.LyDoTuChoi.Trim();
        var now = DateTime.Now;

        lich.TrangThai = "TuChoi";
        lich.LyDoTuChoi = reason;

        _context.TbLichsuduyets.Add(new TbLichsuduyet
        {
            MaLich = lich.MaLich,
            MaAdmin = maAdmin,
            ThoiGianDuyet = now,
            HanhDong = "TuChoi",
            GhiChu = reason
        });

        var caiDat = await _context.TbCaidats.AsNoTracking().FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        if (caiDat == null || caiDat.GuiThongBaoDuyet)
        {
            _context.TbThongbaos.Add(new TbThongbao
            {
                MaNd = lich.MaNd,
                MaLich = lich.MaLich,
                NoiDung = $"Yêu cầu đặt phòng {lich.MaPhongNavigation.KyHieu} ({lich.ThoiGianBatDau:dd/MM/yyyy HH:mm} - {lich.ThoiGianKetThuc:HH:mm}) đã bị từ chối. Lý do: {reason}",
                DaDoc = false,
                NgayTao = now
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(new { message = "Từ chối yêu cầu thành công." });
    }
}
