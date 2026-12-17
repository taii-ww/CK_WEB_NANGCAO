namespace SpaceBook.Web.Models;

public class CalendarViewModel
{
    public List<ToaNhaDto> ToaNha { get; set; } = new();
    public string? Error { get; set; }
}

public class CalendarEventDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = "";
}
