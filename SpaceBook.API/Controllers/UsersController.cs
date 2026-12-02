using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    public UsersController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.TbNguoidungs.Select(x => new NguoiDungDto
        {
            MaND = x.MaNd,
            TenND = x.TenNd,
            Email = x.Email,
            VaiTro = x.VaiTro,
            TrangThai = x.TrangThai,
            MaDinhDanh = x.MaDinhDanh,
            DienThoai = x.DienThoai
        }).ToListAsync();
        return Ok(data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] NguoiDungUpdateDto dto)
    {
        var entity = await _context.TbNguoidungs.FindAsync(id);
        if (entity == null) return NotFound();
        entity.TenNd = dto.TenND; entity.DienThoai = dto.DienThoai; entity.VaiTro = dto.VaiTro; entity.TrangThai = dto.TrangThai;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thành công" });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SpaceBook.API.DTOs.RegisterDto dto)
    {
        if (await _context.TbNguoidungs.AnyAsync(u => u.Email == dto.Email)) return BadRequest(new { message = "Email đã tồn tại" });
        var entity = new TbNguoidung { TenNd = dto.TenND, Email = dto.Email, MatKhauHash = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau), VaiTro = "SV", TrangThai = "HoatDong", MaDinhDanh = dto.MaDinhDanh, DienThoai = dto.DienThoai };
        _context.TbNguoidungs.Add(entity); await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.TbNguoidungs.FindAsync(id);
        if (entity == null) return NotFound();
        // Thay vì xóa cứng (dính khóa ngoại), ta đổi trạng thái thành Khóa
        entity.TrangThai = "Khoa";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã khóa tài khoản" });
    }
}