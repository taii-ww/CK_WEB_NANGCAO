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

    // 2. Lấy chi tiết 1 phòng theo ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _context.TbPhongs
            .Include(p => p.MaToaNavigation)
            .Include(p => p.MaLoaiNavigation)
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
            MoTa = x.MoTa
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