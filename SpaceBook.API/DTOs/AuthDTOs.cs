using System.ComponentModel.DataAnnotations;

namespace SpaceBook.API.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    public string MatKhau { get; set; } = null!;
}

public class RegisterDto
{
    [Required(ErrorMessage = "Tên là bắt buộc")]
    [MaxLength(150)]
    public string TenND { get; set; } = null!;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public string MatKhau { get; set; } = null!;

    public string? MaDinhDanh { get; set; }
    public string? DienThoai { get; set; }
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Mật khẩu cũ là bắt buộc")]
    public string MatKhauCu { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu mới là bắt buộc")]
    [MinLength(6, ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự")]
    public string MatKhauMoi { get; set; } = null!;
}

public class AuthResponseDto
{
    public string Token { get; set; } = null!;
    public string TenND { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public int MaND { get; set; }
}

public class UpdateProfileDto
{
    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [MaxLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự")]
    public string TenND { get; set; } = null!;

    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    public string? DienThoai { get; set; }
}

public class UserProfileDto
{
    public int MaND { get; set; }
    public string TenND { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? MaDinhDanh { get; set; }
    public string? DienThoai { get; set; }
    public string VaiTro { get; set; } = null!;
    public string TrangThai { get; set; } = null!;
}