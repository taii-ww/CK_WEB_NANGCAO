using System.ComponentModel.DataAnnotations;

namespace SpaceBook.API.DTOs;

public class RequestListItemDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieuPhong { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public int MaToa { get; set; }
    public string TenToa { get; set; } = null!;
    public int MaND { get; set; }
    public string TenND { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = null!;
    public string TrangThai { get; set; } = null!;
    public DateTime NgayTao { get; set; }
}

public class PagedRequestsResponseDto
{
    public List<RequestListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class RoomDaySlotDto
{
    public int MaLich { get; set; }
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = null!;
    public string TenND { get; set; } = null!;
}

public class RequestHistoryLogDto
{
    public int MaLog { get; set; }
    public int MaAdmin { get; set; }
    public string TenAdmin { get; set; } = null!;
    public DateTime ThoiGianDuyet { get; set; }
    public string HanhDong { get; set; } = null!;
    public string? GhiChu { get; set; }
}

public class RequestDetailDto
{
    public int MaLich { get; set; }
    public int MaPhong { get; set; }
    public string KyHieuPhong { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public string TenLoaiPhong { get; set; } = null!;
    public int MaToa { get; set; }
    public string TenToa { get; set; } = null!;
    public int MaND { get; set; }
    public string TenND { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int SoNguoi { get; set; }
    public string MucDich { get; set; } = null!;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = null!;
    public string? LyDoTuChoi { get; set; }
    public DateTime NgayTao { get; set; }
    public bool CoTrungLichDaDuyet { get; set; }
    public List<RoomDaySlotDto> LichTrongNgay { get; set; } = new();
    public List<RequestHistoryLogDto> LichSuDuyet { get; set; } = new();
}

public class ApproveRequestDto
{
    [MaxLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
    public string? GhiChu { get; set; }
}

public class RejectRequestDto
{
    [Required(ErrorMessage = "Lý do từ chối là bắt buộc.")]
    [MaxLength(1000, ErrorMessage = "Lý do từ chối tối đa 1000 ký tự.")]
    public string LyDoTuChoi { get; set; } = null!;
}

public class ApprovalHistoryItemDto
{
    public int MaLog { get; set; }
    public int MaLich { get; set; }
    public int MaAdmin { get; set; }
    public string TenAdmin { get; set; } = null!;
    public string VaiTroAdmin { get; set; } = null!;
    public DateTime ThoiGianDuyet { get; set; }
    public string HanhDong { get; set; } = null!;
    public string? GhiChu { get; set; }
    public string KyHieuPhong { get; set; } = null!;
    public string TenNguoiDat { get; set; } = null!;
}

public class PagedApprovalHistoryResponseDto
{
    public List<ApprovalHistoryItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
