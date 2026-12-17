using System.ComponentModel.DataAnnotations;

namespace SpaceBook.API.DTOs;

public class LichDatCreateDto
{
    [Range(1, int.MaxValue)] public int MaPhong { get; set; }
    [Required] public DateTime? ThoiGianBatDau { get; set; }
    [Required] public DateTime? ThoiGianKetThuc { get; set; }
    [Range(1, int.MaxValue)] public int SoNguoi { get; set; }
    [Required, StringLength(500)] public string MucDich { get; set; } = null!;
    [StringLength(1000)] public string? GhiChu { get; set; }
}

public class LichDatCaNhanDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string TenPhong { get; set; } = null!;
    public string KyHieu { get; set; } = null!;
    public int MaToa { get; set; }
    public string TenToa { get; set; } = null!;
    public string TenToaNha => TenToa;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = null!;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = null!;
    public string? LyDoTuChoi { get; set; }
    public DateTime NgayTao { get; set; }
}

public class ThietBiPhongDto
{
    public int MaTB { get; set; }
    public string TenTB { get; set; } = null!;
    public int SoLuong { get; set; }
}

public class KhoangBanDto
{
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
}
