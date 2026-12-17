using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private static readonly HashSet<string> ValidRoomStatuses = new(StringComparer.Ordinal) { "HoatDong", "BaoTri" };
    private readonly AppDbContext _context;

    public RoomsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? maToa,
        [FromQuery] string? trangThai,
        [FromQuery] string? sortBy = "kyHieu")
    {
        var query = _context.TbPhongs
            .AsNoTracking()
            .Include(x => x.MaToaNavigation)
            .Include(x => x.MaLoaiNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.TenPhong.Contains(keyword) || x.KyHieu.Contains(keyword));
        }

        if (maToa.HasValue && maToa.Value > 0)
            query = query.Where(x => x.MaToa == maToa.Value);

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai.Trim());

        query = (sortBy ?? "kyHieu").ToLowerInvariant() switch
        {
            "tenphong" => query.OrderBy(x => x.TenPhong),
            "succhua" => query.OrderBy(x => x.SucChua).ThenBy(x => x.KyHieu),
            "succhua_desc" => query.OrderByDescending(x => x.SucChua).ThenBy(x => x.KyHieu),
            _ => query.OrderBy(x => x.KyHieu)
        };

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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _context.TbPhongs
            .AsNoTracking()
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

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] PhongCreateUpdateDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidRoomStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái phòng chỉ chấp nhận 'HoatDong' hoặc 'BaoTri'." });

        if (!await _context.TbToanhas.AnyAsync(t => t.MaToa == dto.MaToa))
            return BadRequest(new { message = "Tòa nhà không tồn tại." });

        if (!await _context.TbLoaiphongs.AnyAsync(l => l.MaLoai == dto.MaLoai))
            return BadRequest(new { message = "Loại phòng không tồn tại." });

        if (await _context.TbPhongs.AnyAsync(x => x.KyHieu == kyHieu))
            return BadRequest(new { message = "Ký hiệu phòng đã tồn tại." });

        var entity = new TbPhong
        {
            KyHieu = kyHieu,
            TenPhong = dto.TenPhong.Trim(),
            MaToa = dto.MaToa,
            MaLoai = dto.MaLoai,
            Tang = dto.Tang,
            SucChua = dto.SucChua,
            TrangThai = dto.TrangThai,
            HinhAnhUrl = string.IsNullOrWhiteSpace(dto.HinhAnhUrl) ? null : dto.HinhAnhUrl.Trim(),
            MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim()
        };

        _context.TbPhongs.Add(entity);
        await _context.SaveChangesAsync();
        return StatusCode(201, new { message = "Thêm phòng thành công.", id = entity.MaPhong });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] PhongCreateUpdateDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidRoomStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái phòng chỉ chấp nhận 'HoatDong' hoặc 'BaoTri'." });

        var entity = await _context.TbPhongs.FindAsync(id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy phòng." });

        if (!await _context.TbToanhas.AnyAsync(t => t.MaToa == dto.MaToa))
            return BadRequest(new { message = "Tòa nhà không tồn tại." });

        if (!await _context.TbLoaiphongs.AnyAsync(l => l.MaLoai == dto.MaLoai))
            return BadRequest(new { message = "Loại phòng không tồn tại." });

        if (await _context.TbPhongs.AnyAsync(x => x.KyHieu == kyHieu && x.MaPhong != id))
            return BadRequest(new { message = "Ký hiệu phòng đã tồn tại ở phòng khác." });

        entity.KyHieu = kyHieu;
        entity.TenPhong = dto.TenPhong.Trim();
        entity.MaToa = dto.MaToa;
        entity.MaLoai = dto.MaLoai;
        entity.Tang = dto.Tang;
        entity.SucChua = dto.SucChua;
        entity.TrangThai = dto.TrangThai;
        entity.HinhAnhUrl = string.IsNullOrWhiteSpace(dto.HinhAnhUrl) ? null : dto.HinhAnhUrl.Trim();
        entity.MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim();

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật phòng thành công." });
    }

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

        _context.TbPhongThietbis.RemoveRange(entity.TbPhongThietbis);
        _context.TbPhongs.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa phòng thành công." });
    }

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
        return Ok(new { message = "Gán thiết bị thành công." });
    }
}
