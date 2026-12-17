using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class CatalogController : ControllerBase
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.Ordinal) { "HoatDong", "TamNgung" };
    private readonly AppDbContext _context;

    public CatalogController(AppDbContext context) => _context = context;

    // --- TÒA NHÀ ---
    [HttpGet("toanha")]
    public async Task<IActionResult> GetToaNha()
    {
        var data = await _context.TbToanhas
            .AsNoTracking()
            .OrderBy(x => x.KyHieu)
            .Select(x => new ToaNhaDto
            {
                MaToa = x.MaToa,
                KyHieu = x.KyHieu,
                TenToa = x.TenToa,
                DiaChi = x.DiaChi,
                SoTang = x.SoTang,
                TrangThai = x.TrangThai
            })
            .ToListAsync();
        return Ok(data);
    }

    [HttpPost("toanha")]
    public async Task<IActionResult> CreateToaNha([FromBody] ToaNhaDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái tòa nhà không hợp lệ." });
        if (dto.SoTang.HasValue && dto.SoTang.Value <= 0)
            return BadRequest(new { message = "Số tầng phải lớn hơn 0." });
        if (await _context.TbToanhas.AnyAsync(x => x.KyHieu == kyHieu))
            return BadRequest(new { message = "Ký hiệu tòa nhà đã tồn tại." });

        var entity = new TbToanha
        {
            KyHieu = kyHieu,
            TenToa = dto.TenToa.Trim(),
            DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim(),
            SoTang = dto.SoTang,
            TrangThai = dto.TrangThai
        };
        _context.TbToanhas.Add(entity);
        await _context.SaveChangesAsync();
        dto.MaToa = entity.MaToa;
        return Ok(dto);
    }

    [HttpPut("toanha/{id}")]
    public async Task<IActionResult> UpdateToaNha(int id, [FromBody] ToaNhaDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái tòa nhà không hợp lệ." });
        if (dto.SoTang.HasValue && dto.SoTang.Value <= 0)
            return BadRequest(new { message = "Số tầng phải lớn hơn 0." });

        var entity = await _context.TbToanhas.FindAsync(id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy tòa nhà." });

        if (await _context.TbToanhas.AnyAsync(x => x.KyHieu == kyHieu && x.MaToa != id))
            return BadRequest(new { message = "Ký hiệu tòa nhà đã tồn tại." });

        entity.KyHieu = kyHieu;
        entity.TenToa = dto.TenToa.Trim();
        entity.DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim();
        entity.SoTang = dto.SoTang;
        entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpDelete("toanha/{id}")]
    public async Task<IActionResult> DeleteToaNha(int id)
    {
        var entity = await _context.TbToanhas.Include(x => x.TbPhongs).FirstOrDefaultAsync(x => x.MaToa == id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy tòa nhà." });
        if (entity.TbPhongs.Any()) return BadRequest(new { message = "Không thể xóa vì đang có phòng thuộc tòa nhà này." });

        _context.TbToanhas.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa tòa nhà thành công." });
    }

    // --- LOẠI PHÒNG ---
    [HttpGet("loaiphong")]
    public async Task<IActionResult> GetLoaiPhong()
    {
        var data = await _context.TbLoaiphongs
            .AsNoTracking()
            .OrderBy(x => x.KyHieu)
            .Select(x => new LoaiPhongDto
            {
                MaLoai = x.MaLoai,
                KyHieu = x.KyHieu,
                TenLoai = x.TenLoai,
                MoTa = x.MoTa,
                TrangThai = x.TrangThai
            })
            .ToListAsync();
        return Ok(data);
    }

    [HttpPost("loaiphong")]
    public async Task<IActionResult> CreateLoaiPhong([FromBody] LoaiPhongDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái loại phòng không hợp lệ." });
        if (await _context.TbLoaiphongs.AnyAsync(x => x.KyHieu == kyHieu))
            return BadRequest(new { message = "Ký hiệu loại phòng đã tồn tại." });

        var entity = new TbLoaiphong
        {
            KyHieu = kyHieu,
            TenLoai = dto.TenLoai.Trim(),
            MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim(),
            TrangThai = dto.TrangThai
        };
        _context.TbLoaiphongs.Add(entity);
        await _context.SaveChangesAsync();
        dto.MaLoai = entity.MaLoai;
        return Ok(dto);
    }

    [HttpPut("loaiphong/{id}")]
    public async Task<IActionResult> UpdateLoaiPhong(int id, [FromBody] LoaiPhongDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái loại phòng không hợp lệ." });

        var entity = await _context.TbLoaiphongs.FindAsync(id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy loại phòng." });

        if (await _context.TbLoaiphongs.AnyAsync(x => x.KyHieu == kyHieu && x.MaLoai != id))
            return BadRequest(new { message = "Ký hiệu loại phòng đã tồn tại." });

        entity.KyHieu = kyHieu;
        entity.TenLoai = dto.TenLoai.Trim();
        entity.MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim();
        entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpDelete("loaiphong/{id}")]
    public async Task<IActionResult> DeleteLoaiPhong(int id)
    {
        var entity = await _context.TbLoaiphongs.Include(x => x.TbPhongs).FirstOrDefaultAsync(x => x.MaLoai == id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy loại phòng." });
        if (entity.TbPhongs.Any()) return BadRequest(new { message = "Không thể xóa vì đang có phòng thuộc loại này." });

        _context.TbLoaiphongs.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa loại phòng thành công." });
    }

    // --- THIẾT BỊ ---
    [HttpGet("thietbi")]
    public async Task<IActionResult> GetThietBi()
    {
        var data = await _context.TbThietbis
            .AsNoTracking()
            .OrderBy(x => x.KyHieu)
            .Select(x => new ThietBiDto
            {
                MaTB = x.MaTb,
                KyHieu = x.KyHieu,
                TenTB = x.TenTb,
                MoTa = x.MoTa,
                TrangThai = x.TrangThai
            })
            .ToListAsync();
        return Ok(data);
    }

    [HttpPost("thietbi")]
    public async Task<IActionResult> CreateThietBi([FromBody] ThietBiDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái thiết bị không hợp lệ." });
        if (await _context.TbThietbis.AnyAsync(x => x.KyHieu == kyHieu))
            return BadRequest(new { message = "Ký hiệu thiết bị đã tồn tại." });

        var entity = new TbThietbi
        {
            KyHieu = kyHieu,
            TenTb = dto.TenTB.Trim(),
            MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim(),
            TrangThai = dto.TrangThai
        };
        _context.TbThietbis.Add(entity);
        await _context.SaveChangesAsync();
        dto.MaTB = entity.MaTb;
        return Ok(dto);
    }

    [HttpPut("thietbi/{id}")]
    public async Task<IActionResult> UpdateThietBi(int id, [FromBody] ThietBiDto dto)
    {
        var kyHieu = dto.KyHieu.Trim();
        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái thiết bị không hợp lệ." });

        var entity = await _context.TbThietbis.FindAsync(id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy thiết bị." });

        if (await _context.TbThietbis.AnyAsync(x => x.KyHieu == kyHieu && x.MaTb != id))
            return BadRequest(new { message = "Ký hiệu thiết bị đã tồn tại." });

        entity.KyHieu = kyHieu;
        entity.TenTb = dto.TenTB.Trim();
        entity.MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim();
        entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpDelete("thietbi/{id}")]
    public async Task<IActionResult> DeleteThietBi(int id)
    {
        var entity = await _context.TbThietbis.Include(x => x.TbPhongThietbis).FirstOrDefaultAsync(x => x.MaTb == id);
        if (entity == null) return NotFound(new { message = "Không tìm thấy thiết bị." });
        if (entity.TbPhongThietbis.Any()) return BadRequest(new { message = "Không thể xóa vì thiết bị đang được gán cho phòng." });

        _context.TbThietbis.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa thiết bị thành công." });
    }
}
