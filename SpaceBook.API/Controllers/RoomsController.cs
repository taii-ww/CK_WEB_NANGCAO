using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Ai đăng nhập cũng xem được, nhưng chỉ Admin/Manager mới được Sửa/Xóa
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    public RoomsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.TbPhongs.Include(x => x.MaToaNavigation).Include(x => x.MaLoaiNavigation)
            .Select(x => new PhongDto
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
        var x = await _context.TbPhongs.Include(p => p.MaToaNavigation).Include(p => p.MaLoaiNavigation).FirstOrDefaultAsync(p => p.MaPhong == id);
        if (x == null) return NotFound();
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
        var entity = new TbPhong { KyHieu = dto.KyHieu, TenPhong = dto.TenPhong, MaToa = dto.MaToa, MaLoai = dto.MaLoai, Tang = dto.Tang, SucChua = dto.SucChua, TrangThai = dto.TrangThai, HinhAnhUrl = dto.HinhAnhUrl, MoTa = dto.MoTa };
        _context.TbPhongs.Add(entity); await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] PhongCreateUpdateDto dto)
    {
        var entity = await _context.TbPhongs.FindAsync(id);
        if (entity == null) return NotFound();
        entity.KyHieu = dto.KyHieu; entity.TenPhong = dto.TenPhong; entity.MaToa = dto.MaToa; entity.MaLoai = dto.MaLoai;
        entity.Tang = dto.Tang; entity.SucChua = dto.SucChua; entity.TrangThai = dto.TrangThai; entity.HinhAnhUrl = dto.HinhAnhUrl; entity.MoTa = dto.MoTa;
        await _context.SaveChangesAsync(); return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.TbPhongs.Include(x => x.TbLichdats).FirstOrDefaultAsync(x => x.MaPhong == id);
        if (entity == null) return NotFound();
        if (entity.TbLichdats.Any()) return BadRequest(new { message = "Không thể xóa phòng đã có lịch đặt." });
        _context.TbPhongs.Remove(entity); await _context.SaveChangesAsync(); return Ok();
    }
}