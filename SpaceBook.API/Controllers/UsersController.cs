using System.Security.Claims;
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
    private static readonly HashSet<string> ValidRoles = new(StringComparer.Ordinal) { "Admin", "Manager", "GV", "SV" };
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.Ordinal) { "HoatDong", "Khoa" };

    private readonly AppDbContext _context;

    public UsersController(AppDbContext context) => _context = context;

    private int? GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var id) ? id : null;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.TbNguoidungs
            .AsNoTracking()
            .OrderBy(x => x.MaNd)
            .Select(x => new NguoiDungDto
            {
                MaND = x.MaNd,
                TenND = x.TenNd,
                Email = x.Email,
                VaiTro = x.VaiTro,
                TrangThai = x.TrangThai,
                MaDinhDanh = x.MaDinhDanh,
                DienThoai = x.DienThoai
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AdminCreateUserDto dto)
    {
        var email = dto.Email.Trim();
        var maDinhDanh = string.IsNullOrWhiteSpace(dto.MaDinhDanh) ? null : dto.MaDinhDanh.Trim();

        if (!ValidRoles.Contains(dto.VaiTro))
            return BadRequest(new { message = "Vai trò không hợp lệ. Chỉ chấp nhận: Admin, Manager, GV, SV." });

        if (await _context.TbNguoidungs.AnyAsync(u => u.Email == email))
            return BadRequest(new { message = "Email đã tồn tại trong hệ thống." });

        if (maDinhDanh != null && await _context.TbNguoidungs.AnyAsync(u => u.MaDinhDanh == maDinhDanh))
            return BadRequest(new { message = "Mã định danh đã tồn tại trong hệ thống." });

        var entity = new TbNguoidung
        {
            TenNd = dto.TenND.Trim(),
            Email = email,
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
            VaiTro = dto.VaiTro,
            TrangThai = "HoatDong",
            MaDinhDanh = maDinhDanh,
            DienThoai = string.IsNullOrWhiteSpace(dto.DienThoai) ? null : dto.DienThoai.Trim(),
            NgayTao = DateTime.Now
        };

        _context.TbNguoidungs.Add(entity);
        await _context.SaveChangesAsync();

        return StatusCode(201, new { message = "Tạo tài khoản thành công.", id = entity.MaNd });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] NguoiDungUpdateDto dto)
    {
        if (!ValidRoles.Contains(dto.VaiTro))
            return BadRequest(new { message = "Vai trò không hợp lệ." });

        if (!ValidStatuses.Contains(dto.TrangThai))
            return BadRequest(new { message = "Trạng thái không hợp lệ. Chỉ chấp nhận: HoatDong, Khoa." });

        var entity = await _context.TbNguoidungs.FindAsync(id);
        if (entity == null)
            return NotFound(new { message = "Không tìm thấy tài khoản." });

        var currentUserId = GetCurrentUserId();
        if (currentUserId == id)
        {
            if (dto.TrangThai == "Khoa")
                return BadRequest(new { message = "Không thể tự khóa tài khoản Admin đang đăng nhập." });

            if (entity.VaiTro == "Admin" && dto.VaiTro != "Admin")
                return BadRequest(new { message = "Không thể tự hạ quyền tài khoản Admin đang đăng nhập." });
        }

        entity.TenNd = dto.TenND.Trim();
        entity.DienThoai = string.IsNullOrWhiteSpace(dto.DienThoai) ? null : dto.DienThoai.Trim();
        entity.VaiTro = dto.VaiTro;
        entity.TrangThai = dto.TrangThai;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật tài khoản thành công." });
    }

    [HttpPost("{id}/lock")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Lock(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == id)
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });

        var entity = await _context.TbNguoidungs.FindAsync(id);
        if (entity == null)
            return NotFound(new { message = "Không tìm thấy tài khoản." });

        if (entity.TrangThai == "Khoa")
            return BadRequest(new { message = "Tài khoản này đã ở trạng thái khóa." });

        entity.TrangThai = "Khoa";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã khóa tài khoản thành công." });
    }

    [HttpPost("{id}/unlock")]
    public async Task<IActionResult> Unlock(int id)
    {
        var entity = await _context.TbNguoidungs.FindAsync(id);
        if (entity == null)
            return NotFound(new { message = "Không tìm thấy tài khoản." });

        if (entity.TrangThai == "HoatDong")
            return BadRequest(new { message = "Tài khoản này đang hoạt động." });

        entity.TrangThai = "HoatDong";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã mở khóa tài khoản thành công." });
    }
}
