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

public class AdminCreateUserDto
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [MaxLength(150)]
    public string TenND { get; set; } = null!;

    [Required(ErrorMessage = "Email là bắt buộc.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [MaxLength(256)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu ban đầu là bắt buộc.")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
    public string MatKhau { get; set; } = null!;

    [MaxLength(50)]
    public string? MaDinhDanh { get; set; }

    [MaxLength(20)]
    public string? DienThoai { get; set; }

    [Required(ErrorMessage = "Vai trò là bắt buộc.")]
    public string VaiTro { get; set; } = "SV";
}

public class NguoiDungUpdateDto
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [MaxLength(150)]
    public string TenND { get; set; } = null!;

    [MaxLength(20)]
    public string? DienThoai { get; set; }

    [Required(ErrorMessage = "Vai trò là bắt buộc.")]
    public string VaiTro { get; set; } = null!;

    [Required(ErrorMessage = "Trạng thái là bắt buộc.")]
    public string TrangThai { get; set; } = null!;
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
    public List<PhongThietBiItemDto>? ThietBi { get; set; }
}

public class PhongCreateUpdateDto
{
    [Required(ErrorMessage = "Ký hiệu phòng là bắt buộc.")]
    [MaxLength(30)]
    public string KyHieu { get; set; } = null!;

    [Required(ErrorMessage = "Tên phòng là bắt buộc.")]
    [MaxLength(150)]
    public string TenPhong { get; set; } = null!;

    [Required(ErrorMessage = "Tòa nhà là bắt buộc.")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã tòa nhà không hợp lệ.")]
    public int MaToa { get; set; }

    [Required(ErrorMessage = "Loại phòng là bắt buộc.")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã loại phòng không hợp lệ.")]
    public int MaLoai { get; set; }

    [Range(0, 200, ErrorMessage = "Tầng phải từ 0 trở lên.")]
    public int? Tang { get; set; }

    [Range(1, 1000, ErrorMessage = "Sức chứa phải từ 1 đến 1000.")]
    public int SucChua { get; set; }

    [Required]
    public string TrangThai { get; set; } = "HoatDong";

    [MaxLength(500)]
    public string? HinhAnhUrl { get; set; }

    [MaxLength(1000)]
    public string? MoTa { get; set; }
}

public class GanThietBiDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Mã thiết bị không hợp lệ.")]
    public int MaTB { get; set; }

    [Range(1, 1000, ErrorMessage = "Số lượng thiết bị phải từ 1 đến 1000.")]
    public int SoLuong { get; set; }
}

public class PhongThietBiItemDto
{
    public int MaTB { get; set; }
    public string TenTB { get; set; } = null!;
    public int SoLuong { get; set; }
}

public class RoomScheduleSlotDto
{
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = null!;
}

public class RoomSearchResultDto : PhongDto
{
}

public class RoomDetailResponseDto : PhongDto
{
    public List<RoomScheduleSlotDto> LichTrongNgay { get; set; } = new();
}

public class RoomSearchOptionsDto
{
    public List<ToaNhaDto> ToaNha { get; set; } = new();
    public List<LoaiPhongDto> LoaiPhong { get; set; } = new();
    public List<ThietBiDto> ThietBi { get; set; } = new();
}