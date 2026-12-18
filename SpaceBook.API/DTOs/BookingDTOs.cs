using System.ComponentModel.DataAnnotations;

namespace SpaceBook.API.DTOs;

public class LichDatCreateDto
{
    [Required(ErrorMessage = "Phòng là bắt buộc.")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã phòng không hợp lệ.")]
    public int MaPhong { get; set; }

    [Required(ErrorMessage = "Thời gian bắt đầu là bắt buộc.")]
    public DateTime ThoiGianBatDau { get; set; }

    [Required(ErrorMessage = "Thời gian kết thúc là bắt buộc.")]
    public DateTime ThoiGianKetThuc { get; set; }

    [Required(ErrorMessage = "Số người tham gia là bắt buộc.")]
    [Range(1, 1000, ErrorMessage = "Số người tham gia phải từ 1 đến 1000.")]
    public int SoNguoi { get; set; }

    [Required(ErrorMessage = "Mục đích sử dụng là bắt buộc.")]
    [MaxLength(500, ErrorMessage = "Mục đích tối đa 500 ký tự.")]
    public string MucDich { get; set; } = null!;

    [MaxLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
    public string? GhiChu { get; set; }
}

public class LichDatResponseDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieuPhong { get; set; } = null!;
    public string KyHieu { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public string TenToa { get; set; } = null!;
    public int MaND { get; set; }
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = null!;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = null!;
    public DateTime NgayTao { get; set; }
}

public class LichDatPageDto
{
    public List<LichDatResponseDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class MyBookingDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string TenPhong { get; set; } = null!;
    public string TenToa { get; set; } = null!;
    public string KyHieu { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = null!;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = null!;
    public bool CoTheHuy { get; set; }
}

public class MyBookingsPageDto
{
    public List<MyBookingDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

public class LichDatCalendarDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = null!;
}

public class CalendarEventDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = null!;
}
