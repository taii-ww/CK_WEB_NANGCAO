using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")] // Chỉ Admin hoặc Manager mới được gọi
public class CatalogController : ControllerBase
{
    private readonly AppDbContext _context;
    public CatalogController(AppDbContext context) => _context = context;

    // --- TÒA NHÀ ---
    [HttpGet("toanha")]
    public async Task<IActionResult> GetToaNha()
    {
        var data = await _context.TbToanhas.Select(x => new ToaNhaDto
        {
            MaToa = x.MaToa,
            KyHieu = x.KyHieu,
            TenToa = x.TenToa,
            DiaChi = x.DiaChi,
            SoTang = x.SoTang,
            TrangThai = x.TrangThai
        }).ToListAsync();
        return Ok(data);
    }

    [HttpPost("toanha")]
    public async Task<IActionResult> CreateToaNha([FromBody] ToaNhaDto dto)
    {
        var entity = new TbToanha { KyHieu = dto.KyHieu, TenToa = dto.TenToa, DiaChi = dto.DiaChi, SoTang = dto.SoTang, TrangThai = dto.TrangThai };
        _context.TbToanhas.Add(entity);
        await _context.SaveChangesAsync();
        dto.MaToa = entity.MaToa;
        return Ok(dto);
    }

    [HttpPut("toanha/{id}")]
    public async Task<IActionResult> UpdateToaNha(int id, [FromBody] ToaNhaDto dto)
    {
        var entity = await _context.TbToanhas.FindAsync(id);
        if (entity == null) return NotFound();
        entity.KyHieu = dto.KyHieu; entity.TenToa = dto.TenToa; entity.DiaChi = dto.DiaChi; entity.SoTang = dto.SoTang; entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpDelete("toanha/{id}")]
    public async Task<IActionResult> DeleteToaNha(int id)
    {
        var entity = await _context.TbToanhas.Include(x => x.TbPhongs).FirstOrDefaultAsync(x => x.MaToa == id);
        if (entity == null) return NotFound();
        if (entity.TbPhongs.Any()) return BadRequest(new { message = "Không thể xóa vì đang có phòng thuộc tòa nhà này." });
        _context.TbToanhas.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok();
    }

    // --- LOẠI PHÒNG (Tương tự Tòa nhà) ---
    [HttpGet("loaiphong")]
    public async Task<IActionResult> GetLoaiPhong()
    {
        var data = await _context.TbLoaiphongs.Select(x => new LoaiPhongDto { MaLoai = x.MaLoai, KyHieu = x.KyHieu, TenLoai = x.TenLoai, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToListAsync();
        return Ok(data);
    }

    [HttpPost("loaiphong")]
    public async Task<IActionResult> CreateLoaiPhong([FromBody] LoaiPhongDto dto)
    {
        var entity = new TbLoaiphong { KyHieu = dto.KyHieu, TenLoai = dto.TenLoai, MoTa = dto.MoTa, TrangThai = dto.TrangThai };
        _context.TbLoaiphongs.Add(entity); await _context.SaveChangesAsync(); dto.MaLoai = entity.MaLoai;
        return Ok(dto);
    }

    [HttpPut("loaiphong/{id}")]
    public async Task<IActionResult> UpdateLoaiPhong(int id, [FromBody] LoaiPhongDto dto)
    {
        var entity = await _context.TbLoaiphongs.FindAsync(id);
        if (entity == null) return NotFound();
        entity.KyHieu = dto.KyHieu; entity.TenLoai = dto.TenLoai; entity.MoTa = dto.MoTa; entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync(); return Ok(dto);
    }

    [HttpDelete("loaiphong/{id}")]
    public async Task<IActionResult> DeleteLoaiPhong(int id)
    {
        var entity = await _context.TbLoaiphongs.Include(x => x.TbPhongs).FirstOrDefaultAsync(x => x.MaLoai == id);
        if (entity == null) return NotFound();
        if (entity.TbPhongs.Any()) return BadRequest(new { message = "Không thể xóa vì đang có phòng thuộc loại này." });
        _context.TbLoaiphongs.Remove(entity); await _context.SaveChangesAsync(); return Ok();
    }

    // --- THIẾT BỊ (Tương tự) ---
    [HttpGet("thietbi")]
    public async Task<IActionResult> GetThietBi()
    {
        var data = await _context.TbThietbis.Select(x => new ThietBiDto { MaTB = x.MaTb, KyHieu = x.KyHieu, TenTB = x.TenTb, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToListAsync();
        return Ok(data);
    }

    [HttpPost("thietbi")]
    public async Task<IActionResult> CreateThietBi([FromBody] ThietBiDto dto)
    {
        var entity = new TbThietbi { KyHieu = dto.KyHieu, TenTb = dto.TenTB, MoTa = dto.MoTa, TrangThai = dto.TrangThai };
        _context.TbThietbis.Add(entity); await _context.SaveChangesAsync(); dto.MaTB = entity.MaTb;
        return Ok(dto);
    }

    [HttpPut("thietbi/{id}")]
    public async Task<IActionResult> UpdateThietBi(int id, [FromBody] ThietBiDto dto)
    {
        var entity = await _context.TbThietbis.FindAsync(id);
        if (entity == null) return NotFound();
        entity.KyHieu = dto.KyHieu; entity.TenTb = dto.TenTB; entity.MoTa = dto.MoTa; entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync(); return Ok(dto);
    }

    [HttpDelete("thietbi/{id}")]
    public async Task<IActionResult> DeleteThietBi(int id)
    {
        var entity = await _context.TbThietbis.Include(x => x.TbPhongThietbis).FirstOrDefaultAsync(x => x.MaTb == id);
        if (entity == null) return NotFound();
        if (entity.TbPhongThietbis.Any()) return BadRequest(new { message = "Không thể xóa vì thiết bị đang được gán cho phòng." });
        _context.TbThietbis.Remove(entity); await _context.SaveChangesAsync(); return Ok();
    }
}