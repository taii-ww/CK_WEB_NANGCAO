namespace SpaceBook.Web.Models;

public class MyBookingDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string TenPhong { get; set; } = "";
    public string TenToa { get; set; } = "";
    public string KyHieu { get; set; } = "";
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = "";
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = "";

    public string TrangThaiHienThi => TrangThai == "DaDuyet" && ThoiGianKetThuc <= DateTime.Now ? "HoanThanh" : TrangThai;
    public bool CoTheHuy => (TrangThai == "ChoDuyet" || TrangThai == "DaDuyet") && ThoiGianBatDau > DateTime.Now;
    public string TenTrangThai => TrangThaiHienThi switch
    {
        "ChoDuyet" => "Chờ duyệt", "DaDuyet" => "Đã duyệt", "TuChoi" => "Từ chối",
        "Huy" => "Đã hủy", "HoanThanh" => "Hoàn thành", _ => TrangThai
    };
}

public class MyBookingsApiPage
{
    public List<MyBookingDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

public class MyBookingsViewModel
{
    public bool IsHistory { get; set; }
    public string? Search { get; set; }
    public string? Building { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; }
    public int Total { get; set; }
    public int TotalPages { get; set; }
    public string? Error { get; set; }
    public List<string> Buildings { get; set; } = new();
    public List<MyBookingDto> Bookings { get; set; } = new();
}
