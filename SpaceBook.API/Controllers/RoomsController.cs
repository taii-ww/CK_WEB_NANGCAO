using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Yêu cầu đăng nhập đối với tất cả các action trong controller này
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    public RoomsController(AppDbContext context) => _context = context;

    // 1. Lấy danh sách phòng (có hỗ trợ tìm kiếm, lọc)
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? maToa, [FromQuery] string? trangThai)
    {
        var query = _context.TbPhongs
            .Include(x => x.MaToaNavigation)
            .Include(x => x.MaLoaiNavigation)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.TenPhong.Contains(search) || x.KyHieu.Contains(search));

        if (maToa.HasValue && maToa > 0)
            query = query.Where(x => x.MaToa == maToa);

        if (!string.IsNullOrEmpty(trangThai))
            query = query.Where(x => x.TrangThai == trangThai);

        var data = await query.Select(x => new PhongDto
        {
            MaPhong = x.MaPhong,
            KyHieu = x.KyHieu,
            TenPhong = x.TenPhong,
            MaToa = x.MaToa,
            TenToa = x.MaToaNavigation.TenToa,
            MaLoai = x.MaLoai,
            TenLoai = x.MaLoaiNavigation.TenLoai,
            Tang = x.Tang,
            SucChua = x.SucChua,
            TrangThai = x.TrangThai,
            HinhAnhUrl = x.HinhAnhUrl,
            MoTa = x.MoTa
        }).ToListAsync();

        return Ok(data);
    }

    [HttpGet("search-options")]
    public async Task<IActionResult> GetSearchOptions()
    {
        var toaNha = await _context.TbToanhas.AsNoTracking().OrderBy(x => x.TenToa)
            .Select(x => new { maToa = x.MaToa, tenToa = x.TenToa }).ToListAsync();
        var loaiPhong = await _context.TbLoaiphongs.AsNoTracking().OrderBy(x => x.TenLoai)
            .Select(x => new { maLoai = x.MaLoai, tenLoai = x.TenLoai }).ToListAsync();
        var thietBi = await _context.TbThietbis.AsNoTracking().OrderBy(x => x.TenTb)
            .Select(x => new { maTB = x.MaTb, tenTB = x.TenTb }).ToListAsync();
        return Ok(new { toaNha, loaiPhong, thietBi });
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable([FromQuery] DateTime? thoiGianBatDau, [FromQuery] DateTime? thoiGianKetThuc,
        [FromQuery] int? soNguoi, [FromQuery] int? maToa, [FromQuery] int? maLoai,
        [FromQuery] int[]? maTB, [FromQuery] string? sapXep)
    {
        if (!thoiGianBatDau.HasValue || !thoiGianKetThuc.HasValue ||
            thoiGianBatDau.Value.Kind != DateTimeKind.Unspecified || thoiGianKetThuc.Value.Kind != DateTimeKind.Unspecified ||
            thoiGianBatDau.Value.Ticks % TimeSpan.TicksPerSecond != 0 || thoiGianKetThuc.Value.Ticks % TimeSpan.TicksPerSecond != 0 ||
            thoiGianBatDau.Value <= DateTime.Now || thoiGianBatDau >= thoiGianKetThuc ||
            soNguoi <= 0 || maToa <= 0 || maLoai <= 0 || (maTB != null && maTB.Any(id => id <= 0)) ||
            (sapXep != null && sapXep != "phuHop" && sapXep != "sucChua"))
            return BadRequest(new { message = "Tiêu chí tìm kiếm không hợp lệ." });

        var start = thoiGianBatDau.Value;
        var end = thoiGianKetThuc.Value;
        var query = _context.TbPhongs.AsNoTracking().Where(p => p.TrangThai == "HoatDong" &&
            !p.TbLichdats.Any(l => (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet") &&
                start < l.ThoiGianKetThuc && end > l.ThoiGianBatDau));
        if (soNguoi.HasValue) query = query.Where(p => p.SucChua >= soNguoi.Value);
        if (maToa.HasValue) query = query.Where(p => p.MaToa == maToa.Value);
        if (maLoai.HasValue) query = query.Where(p => p.MaLoai == maLoai.Value);
        foreach (var id in (maTB ?? Array.Empty<int>()).Distinct())
            query = query.Where(p => p.TbPhongThietbis.Any(t => t.MaTb == id));

        var data = await query.OrderBy(p => p.SucChua).ThenBy(p => p.MaPhong).Select(p => new PhongDto
        {
            MaPhong = p.MaPhong, KyHieu = p.KyHieu, TenPhong = p.TenPhong, MaToa = p.MaToa,
            TenToa = p.MaToaNavigation.TenToa, MaLoai = p.MaLoai, TenLoai = p.MaLoaiNavigation.TenLoai,
            Tang = p.Tang, SucChua = p.SucChua, TrangThai = p.TrangThai, HinhAnhUrl = p.HinhAnhUrl, MoTa = p.MoTa
        }).ToListAsync();
        return Ok(new { total = data.Count, items = data });
    }

    [HttpGet("{id:int}/availability")]
    public async Task<IActionResult> GetAvailability(int id, [FromQuery] DateTime? ngay)
    {
        if (!ngay.HasValue || ngay.Value.Kind != DateTimeKind.Unspecified || ngay.Value.Date == DateTime.MaxValue.Date)
            return BadRequest(new { message = "Ngày không hợp lệ." });
        if (!await _context.TbPhongs.AnyAsync(p => p.MaPhong == id))
            return NotFound(new { message = "Không tìm thấy phòng." });
        var start = ngay.Value.Date;
        var end = start.AddDays(1);
        var intervals = await _context.TbLichdats.AsNoTracking()
            .Where(l => l.MaPhong == id && (l.TrangThai == "ChoDuyet" || l.TrangThai == "DaDuyet") &&
                l.ThoiGianBatDau < end && l.ThoiGianKetThuc > start)
            .OrderBy(l => l.ThoiGianBatDau)
            .Select(l => new KhoangBanDto { ThoiGianBatDau = l.ThoiGianBatDau, ThoiGianKetThuc = l.ThoiGianKetThuc })
            .ToListAsync();
        return Ok(new { maPhong = id, ngay = start, khoangBan = intervals });
    }

    // 2. Lấy chi tiết 1 phòng theo ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _context.TbPhongs
            .Include(p => p.MaToaNavigation)
            .Include(p => p.MaLoaiNavigation)
            .Include(p => p.TbPhongThietbis).ThenInclude(t => t.MaTbNavigation)
            .FirstOrDefaultAsync(p => p.MaPhong == id);

        if (x == null) return NotFound(new { message = "Không tìm thấy phòng." });

        return Ok(new PhongDto
        {
            MaPhong = x.MaPhong,
            KyHieu = x.KyHieu,
            TenPhong = x.TenPhong,
            MaToa = x.MaToa,
            TenToa = x.MaToaNavigation.TenToa,
            MaLoai = x.MaLoai,
            TenLoai = x.MaLoaiNavigation.TenLoai,
            Tang = x.Tang,
            SucChua = x.SucChua,
            TrangThai = x.TrangThai,
            HinhAnhUrl = x.HinhAnhUrl,
            MoTa = x.MoTa,
            ThietBi = x.TbPhongThietbis.Select(t => new ThietBiPhongDto
            {
                MaTB = t.MaTb, TenTB = t.MaTbNavigation.TenTb, SoLuong = t.SoLuong
            }).ToList()
        });
    }

    // 3. Thêm phòng mới
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] PhongCreateUpdateDto dto)
    {
        // Kiểm tra trùng ký hiệu
        if (await _context.TbPhongs.AnyAsync(x => x.KyHieu == dto.KyHieu))
            return BadRequest(new { message = "Ký hiệu phòng đã tồn tại." });

        var entity = new TbPhong
        {
            KyHieu = dto.KyHieu,
            TenPhong = dto.TenPhong,
            MaToa = dto.MaToa,
            MaLoai = dto.MaLoai,
            Tang = dto.Tang,
            SucChua = dto.SucChua,
            TrangThai = dto.TrangThai,
            HinhAnhUrl = dto.HinhAnhUrl,
            MoTa = dto.MoTa
        };

        _context.TbPhongs.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Thêm phòng thành công", id = entity.MaPhong });
    }

    // 4. Cập nhật thông tin phòng
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] PhongCreateUpdateDto dto)
    {
        var entity = await _context.TbPhongs.FindAsync(id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy phòng." });

        // Kiểm tra trùng ký hiệu với phòng khác
        if (await _context.TbPhongs.AnyAsync(x => x.KyHieu == dto.KyHieu && x.MaPhong != id))
            return BadRequest(new { message = "Ký hiệu phòng đã tồn tại ở phòng khác." });

        entity.KyHieu = dto.KyHieu;
        entity.TenPhong = dto.TenPhong;
        entity.MaToa = dto.MaToa;
        entity.MaLoai = dto.MaLoai;
        entity.Tang = dto.Tang;
        entity.SucChua = dto.SucChua;
        entity.TrangThai = dto.TrangThai;
        entity.HinhAnhUrl = dto.HinhAnhUrl;
        entity.MoTa = dto.MoTa;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thành công" });
    }

    // 5. Xóa phòng
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.TbPhongs
            .Include(x => x.TbLichdats)
            .Include(x => x.TbPhongThietbis)
            .FirstOrDefaultAsync(x => x.MaPhong == id);

        if (entity == null) return NotFound(new { message = "Không tìm thấy phòng." });

        if (entity.TbLichdats.Any())
            return BadRequest(new { message = "Không thể xóa phòng đã có lịch đặt." });

        // Xóa các thiết bị liên kết trước khi xóa phòng
        _context.TbPhongThietbis.RemoveRange(entity.TbPhongThietbis);

        _context.TbPhongs.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa phòng thành công" });
    }

    // 6. Gán thiết bị cho phòng
    public class GanThietBiDto { public int MaTB { get; set; } public int SoLuong { get; set; } }

    [HttpPost("{id}/thietbi")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GanThietBi(int id, [FromBody] GanThietBiDto dto)
    {
        var phongExists = await _context.TbPhongs.AnyAsync(x => x.MaPhong == id);
        if (!phongExists) return NotFound(new { message = "Không tìm thấy phòng." });

        var tbExists = await _context.TbThietbis.AnyAsync(x => x.MaTb == dto.MaTB);
        if (!tbExists) return BadRequest(new { message = "Thiết bị không tồn tại." });

        var existing = await _context.TbPhongThietbis.FirstOrDefaultAsync(x => x.MaPhong == id && x.MaTb == dto.MaTB);

        if (existing != null)
            existing.SoLuong = dto.SoLuong;
        else
            _context.TbPhongThietbis.Add(new TbPhongThietbi { MaPhong = id, MaTb = dto.MaTB, SoLuong = dto.SoLuong });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Gán thiết bị thành công" });
    }
}