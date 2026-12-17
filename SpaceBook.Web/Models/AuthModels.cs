namespace SpaceBook.Web.Models;

public class LoginRequest
{
    public string Email { get; set; } = null!;
    public string MatKhau { get; set; } = null!;
}

public class LoginResponse
{
    public string Token { get; set; } = null!;
    public string TenND { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public int MaND { get; set; }
}

public class ProfileViewModel
{
    public int MaND { get; set; }
    public string TenND { get; set; } = "";
    public string Email { get; set; } = "";
    public string? DienThoai { get; set; }
    public string? MaDinhDanh { get; set; }
    public string VaiTro { get; set; } = "";
    public string TrangThai { get; set; } = "";
}