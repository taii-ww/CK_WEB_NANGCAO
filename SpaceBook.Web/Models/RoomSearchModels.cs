namespace SpaceBook.Web.Models;

public class RoomSearchCriteria
{
    public string? Ngay { get; set; }
    public string? GioBatDau { get; set; }
    public string? GioKetThuc { get; set; }
    public int? SoNguoi { get; set; }
    public int? MaToa { get; set; }
    public int? MaLoai { get; set; }
    public List<int> MaTB { get; set; } = new();
    public string? SapXep { get; set; }
}

public class RoomSearchOptions
{
    public List<ToaNhaDto> ToaNha { get; set; } = new();
    public List<LoaiPhongDto> LoaiPhong { get; set; } = new();
    public List<ThietBiDto> ThietBi { get; set; } = new();
}

public class RoomEquipmentDto
{
    public int MaTB { get; set; }
    public string TenTB { get; set; } = "";
    public int SoLuong { get; set; }
}

public class RoomSearchItem : PhongDto
{
    public List<RoomEquipmentDto> ThietBi { get; set; } = new();
}

public class RoomSearchResponse
{
    public int Total { get; set; }
    public List<RoomSearchItem> Items { get; set; } = new();
}

public class RoomAvailabilityResponse
{
    public List<RoomScheduleItem> KhoangBan { get; set; } = new();
}

public class RoomScheduleItem
{
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = "";
}

public class RoomSearchViewModel
{
    public RoomSearchCriteria Criteria { get; set; } = new();
    public RoomSearchOptions Options { get; set; } = new();
    public List<RoomSearchItem> Rooms { get; set; } = new();
    public int Total { get; set; }
    public string? Error { get; set; }
}

public class RoomDetailViewModel
{
    public RoomSearchCriteria Criteria { get; set; } = new();
    public PhongDto Room { get; set; } = new();
    public List<RoomEquipmentDto> Equipment { get; set; } = new();
    public List<RoomScheduleItem> Schedule { get; set; } = new();
    public string? Error { get; set; }
}

public class RoomDetailApiDto : PhongDto
{
    public List<RoomEquipmentDto> ThietBi { get; set; } = new();
    public List<RoomScheduleItem> LichTrongNgay { get; set; } = new();
}
