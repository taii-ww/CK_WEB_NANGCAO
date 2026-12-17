using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpaceBook.API.Data;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }
    //Đăng nhập
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _context.TbNguoidungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
        // Kiểm tra nếu user không tồn tại hoặc mật khẩu không đúng
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.MatKhau, user.MatKhauHash))
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng." });

        if (user.TrangThai == "Khoa")
            return StatusCode(403, new { message = "Tài khoản của bạn đã bị khóa." });

        var token = GenerateJwtToken(user);

        return Ok(new AuthResponseDto
        {
            Token = token,
            TenND = user.TenNd,
            VaiTro = user.VaiTro,
            MaND = user.MaNd
        });
    }
    // Đăng ký
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _context.TbNguoidungs.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(new { message = "Email này đã được sử dụng." });

        if (!string.IsNullOrEmpty(dto.MaDinhDanh) && await _context.TbNguoidungs.AnyAsync(u => u.MaDinhDanh == dto.MaDinhDanh))
            return BadRequest(new { message = "Mã định danh này đã được sử dụng." });

        var user = new TbNguoidung
        {
            TenNd = dto.TenND,
            Email = dto.Email,
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
            VaiTro = "SV", // Mặc định đăng ký là Sinh viên
            TrangThai = "HoatDong",
            MaDinhDanh = dto.MaDinhDanh,
            DienThoai = dto.DienThoai,
            NgayTao = DateTime.Now
        };
        //Lưu
        _context.TbNguoidungs.Add(user);
        await _context.SaveChangesAsync();

        return StatusCode(201, new { message = "Đăng ký thành công." });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        // Lấy MaND từ Claim của JWT
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maNdClaim) || !int.TryParse(maNdClaim, out int maNd))
            return Unauthorized();

        var user = await _context.TbNguoidungs.FindAsync(maNd);
        if (user == null) return NotFound();

        if (!BCrypt.Net.BCrypt.Verify(dto.MatKhauCu, user.MatKhauHash))
            return BadRequest(new { message = "Mật khẩu cũ không đúng." });

        user.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(dto.MatKhauMoi);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đổi mật khẩu thành công." });
    }
    // Lấy thông tin người dùng từ JWT
    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maNdClaim) || !int.TryParse(maNdClaim, out int maNd))
            return Unauthorized(new { message = "Không xác định được tài khoản từ token." });

        var user = await _context.TbNguoidungs
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.MaNd == maNd);

        if (user == null)
            return NotFound(new { message = "Không tìm thấy thông tin tài khoản." });

        return Ok(new UserProfileDto
        {
            MaND = user.MaNd,
            TenND = user.TenNd,
            Email = user.Email,
            MaDinhDanh = user.MaDinhDanh,
            DienThoai = user.DienThoai,
            VaiTro = user.VaiTro,
            TrangThai = user.TrangThai
        });
    }
    // Cập nhật người dùng trong phần thông tin người dùng
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(maNdClaim) || !int.TryParse(maNdClaim, out int maNd))
            return Unauthorized();

        var user = await _context.TbNguoidungs.FindAsync(maNd);
        if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản." });

        user.TenNd = dto.TenND.Trim();
        user.DienThoai = string.IsNullOrWhiteSpace(dto.DienThoai) ? null : dto.DienThoai.Trim();
        await _context.SaveChangesAsync();

        return Ok(new { message = "Cập nhật thành công", tenND = user.TenNd, dienThoai = user.DienThoai });
    }
    // Lưu vào JWT
    private string GenerateJwtToken(TbNguoidung user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.MaNd.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.TenNd),
            new Claim(ClaimTypes.Role, user.VaiTro) // Phân quyền theo VaiTro (Admin, GV, SV, Manager)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["DurationInMinutes"]!)),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}