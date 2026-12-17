namespace SpaceBook.API.DTOs;

public class DashboardRecentBookingDto
{
    public int MaLich { get; set; }
    public string TenND { get; set; } = null!;
    public string VaiTro { get; set; } = null!;
    public string KyHieuPhong { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public string TrangThai { get; set; } = null!;
}

public class BuildingDistributionDto
{
    public int MaToa { get; set; }
    public string TenToa { get; set; } = null!;
    public int BookingCount { get; set; }
}

public class WeeklyUsagePointDto
{
    public string Label { get; set; } = null!;
    public int CurrentWeekCount { get; set; }
    public int PreviousWeekCount { get; set; }
}

public class DashboardStatsDto
{
    public string Role { get; set; } = null!;
    public int TotalAccounts { get; set; }
    public int TotalRooms { get; set; }
    public int ActiveRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int TotalBookings { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedBookings { get; set; }
    public int UpcomingBookings { get; set; }
    public List<WeeklyUsagePointDto> WeeklyUsage { get; set; } = new();
    public List<BuildingDistributionDto> BuildingDistribution { get; set; } = new();
    public List<DashboardRecentBookingDto> RecentBookings { get; set; } = new();
}

public class TimelinePointDto
{
    public string Label { get; set; } = null!;
    public int Count { get; set; }
}

public class TopRoomUsageDto
{
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = null!;
    public string TenPhong { get; set; } = null!;
    public string TenToa { get; set; } = null!;
    public int BookingCount { get; set; }
    public double ApprovedHours { get; set; }
}

public class AnalyticsOverviewDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? MaToa { get; set; }
    public string GroupBy { get; set; } = "month";
    public int TotalAccounts { get; set; }
    public int TotalRooms { get; set; }
    public int ActiveRooms { get; set; }
    public int TotalBookings { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedBookings { get; set; }
    public double TotalApprovedHours { get; set; }
    public double TotalAvailableHours { get; set; }
    public double UtilizationRatePercent { get; set; }
    public string UtilizationFormulaNote { get; set; } = null!;
    public List<TimelinePointDto> Timeline { get; set; } = new();
    public List<TopRoomUsageDto> TopRooms { get; set; } = new();
}
