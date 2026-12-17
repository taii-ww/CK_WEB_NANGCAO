using System.ComponentModel.DataAnnotations;

namespace SpaceBook.API.DTOs;

// --- TÒA NHÀ ---
public class ToaNhaDto
{
    public int MaToa { get; set; }
    [Required] public string KyHieu { get; set; } = null!;
    [Required] public string TenToa { get; set; } = null!;
    public string? DiaChi { get; set; }
    public int? SoTang { get; set; }
    public string TrangThai { get; set; } = "HoatDong";
}

// --- LOẠI PHÒNG ---
public class LoaiPhongDto
{
    public int MaLoai { get; set; }
    [Required] public string KyHieu { get; set; } = null!;
    [Required] public string TenLoai { get; set; } = null!;
    public string? MoTa { get; set; }
    public string TrangThai { get; set; } = "HoatDong";
}

// --- THIẾT BỊ ---
public class ThietBiDto
{
    public int MaTB { get; set; }
    [Required] public string KyHieu { get; set; } = null!;
    [Required] public string TenTB { get; set; } = null!;
    public string? MoTa { get; set; }
    public string TrangThai { get; set; } = "HoatDong";
}

// --- NGƯỜI DÙNG ---
public class NguoiDungDto
{
    public int MaND { get; set; }
    public string TenND { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public string TrangThai { get; set; } = null!;
    public string? MaDinhDanh { get; set; }
    public string? DienThoai { get; set; }
}

public class NguoiDungUpdateDto
{
    [Required] public string TenND { get; set; } = null!;
    public string? DienThoai { get; set; }
    [Required] public string VaiTro { get; set; } = null!;
    [Required] public string TrangThai { get; set; } = null!;
}

// --- PHÒNG ---
public class PhongDto
{
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public int MaToa { get; set; }
    public string TenToa { get; set; } = null!;
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = null!;
    public int? Tang { get; set; }
    public int SucChua { get; set; }
    public string TrangThai { get; set; } = null!;
    public string? HinhAnhUrl { get; set; }
    public string? MoTa { get; set; }
    public List<ThietBiPhongDto>? ThietBi { get; set; }
}

public class PhongCreateUpdateDto
{
    [Required] public string KyHieu { get; set; } = null!;
    [Required] public string TenPhong { get; set; } = null!;
    [Required] public int MaToa { get; set; }
    [Required] public int MaLoai { get; set; }
    public int? Tang { get; set; }
    [Range(1, 1000)] public int SucChua { get; set; }
    public string TrangThai { get; set; } = "HoatDong";
    public string? HinhAnhUrl { get; set; }
    public string? MoTa { get; set; }
}