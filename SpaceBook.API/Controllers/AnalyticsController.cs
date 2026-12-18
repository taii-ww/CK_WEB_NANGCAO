using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    private static DateTime StartOfWeekMonday(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.Date.AddDays(-diff);
    }
    // Hiển thị giao diện dashboard tùy theo vai trò người dùng (Admin, Manager, SV)
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] int weekOffset = 0)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "SV";
        var maNdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(maNdClaim, out var maNd);

        var isStaff = role == "Admin" || role == "Manager";
        var now = DateTime.Now;
        //Thống kê tổng người dùng, tổng phòng, tổng lượt đặt, lượt đang chờ duyệt, lượt đã duyệt, lượt sắp tới
        var totalAccounts = isStaff ? await _context.TbNguoidungs.AsNoTracking().CountAsync() : 0;
        var totalRooms = isStaff ? await _context.TbPhongs.AsNoTracking().CountAsync() : 0;
        var activeRooms = isStaff ? await _context.TbPhongs.AsNoTracking().CountAsync(p => p.TrangThai == "HoatDong") : 0;
        var maintenanceRooms = isStaff ? await _context.TbPhongs.AsNoTracking().CountAsync(p => p.TrangThai == "BaoTri") : 0;
        // Lấy tất cả lịch đặt phòng
        var bookingsBaseQuery = _context.TbLichdats
            .AsNoTracking()
            .Include(l => l.MaNdNavigation)
            .Include(l => l.MaPhongNavigation)
                .ThenInclude(p => p.MaToaNavigation)
            .AsQueryable();
        // Nếu là sinh viên thì chỉ lấy lịch của chính họ, còn Admin và Manager thì lấy tất cả
        if (!isStaff)
            bookingsBaseQuery = bookingsBaseQuery.Where(l => l.MaNd == maNd);

        // Không tính lịch đã hủy vào số lượt sử dụng thực tế
        var validBookingsQuery = bookingsBaseQuery.Where(l => l.TrangThai != "Huy");
        //Thống kê tổng lượt đặt, lượt đang chờ duyệt, lượt đã duyệt, lượt sắp tới
        var totalBookings = await validBookingsQuery.CountAsync();
        var pendingRequests = await bookingsBaseQuery.CountAsync(l => l.TrangThai == "ChoDuyet");
        var approvedBookings = await bookingsBaseQuery.CountAsync(l => l.TrangThai == "DaDuyet");
        var upcomingBookings = await bookingsBaseQuery.CountAsync(l => l.TrangThai == "DaDuyet" && l.ThoiGianBatDau >= now);

        // Tần suất sử dụng theo tuần (Thứ 2 -> CN)
        var currentWeekStart = StartOfWeekMonday(now).AddDays(weekOffset * 7);
        var currentWeekEnd = currentWeekStart.AddDays(7);
        var prevWeekStart = currentWeekStart.AddDays(-7);
        // Lấy tất cả lịch đặt trong 2 tuần (tuần hiện tại và tuần trước), không tính lịch đã hủy
        var twoWeeksDates = await validBookingsQuery
            .Where(l => l.ThoiGianBatDau >= prevWeekStart && l.ThoiGianBatDau < currentWeekEnd)
            .Select(l => l.ThoiGianBatDau)
            .ToListAsync();

        var dayLabels = new[] { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "CN" };
        var weeklyUsage = new List<WeeklyUsagePointDto>();
        for (int i = 0; i < 7; i++)
        {
            var curDay = currentWeekStart.AddDays(i);
            var prevDay = prevWeekStart.AddDays(i);
            weeklyUsage.Add(new WeeklyUsagePointDto
            {
                Label = dayLabels[i],
                CurrentWeekCount = twoWeeksDates.Count(d => d.Date == curDay),
                PreviousWeekCount = twoWeeksDates.Count(d => d.Date == prevDay)
            });
        }

        // Phân bố theo tòa nhà (loại lịch đã hủy)
        var buildingDistribution = await _context.TbToanhas
            .AsNoTracking()
            .Select(t => new BuildingDistributionDto
            {
                MaToa = t.MaToa,
                TenToa = t.TenToa,
                BookingCount = t.TbPhongs
                    .SelectMany(p => p.TbLichdats)
                    .Count(l => l.TrangThai != "Huy" && (isStaff || l.MaNd == maNd))
            })
            .OrderByDescending(b => b.BookingCount)
            .ToListAsync();
        // Lượt đặt gần đây của người dùng, không tính lịch đã hủy
        var recentBookings = await bookingsBaseQuery
            .OrderByDescending(l => l.NgayTao)
            .ThenByDescending(l => l.MaLich)
            .Take(5)
            .Select(l => new DashboardRecentBookingDto
            {
                MaLich = l.MaLich,
                TenND = l.MaNdNavigation.TenNd,
                VaiTro = l.MaNdNavigation.VaiTro,
                KyHieuPhong = l.MaPhongNavigation.KyHieu,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                TrangThai = l.TrangThai
            })
            .ToListAsync();

        return Ok(new DashboardStatsDto
        {
            Role = role,
            TotalAccounts = totalAccounts,
            TotalRooms = totalRooms,
            ActiveRooms = activeRooms,
            MaintenanceRooms = maintenanceRooms,
            TotalBookings = totalBookings,
            PendingRequests = pendingRequests,
            ApprovedBookings = approvedBookings,
            UpcomingBookings = upcomingBookings,
            WeeklyUsage = weeklyUsage,
            BuildingDistribution = buildingDistribution,
            RecentBookings = recentBookings
        });
    }

    [HttpGet("overview")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetOverview(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int? maToa,
        [FromQuery] string? groupBy = "month")
    {
        var normalizedGroupBy = string.Equals(groupBy, "week", StringComparison.OrdinalIgnoreCase) ? "week" : "month";
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            return BadRequest(new { message = "Ngày bắt đầu không được lớn hơn ngày kết thúc." });

        // Lấy tất cả phòng, có thể lọc theo tòa nhà nếu maToa được cung cấp
        var roomsQuery = _context.TbPhongs.AsNoTracking().AsQueryable();
        if (maToa.HasValue && maToa.Value > 0)
            roomsQuery = roomsQuery.Where(p => p.MaToa == maToa.Value);

        var totalAccounts = await _context.TbNguoidungs.AsNoTracking().CountAsync();
        var totalRooms = await roomsQuery.CountAsync();
        var activeRooms = await roomsQuery.CountAsync(p => p.TrangThai == "HoatDong");
        // Lấy tất cả lịch đặt phòng, có thể lọc theo tòa nhà và khoảng thời gian nếu được cung cấp
        var bookingsQuery = _context.TbLichdats
            .AsNoTracking()
            .Include(l => l.MaPhongNavigation)
                .ThenInclude(p => p.MaToaNavigation)
            .AsQueryable();
        // Lọc theo tòa nhà nếu maToa được cung cấp
        if (maToa.HasValue && maToa.Value > 0)
            bookingsQuery = bookingsQuery.Where(l => l.MaPhongNavigation.MaToa == maToa.Value);

        // Lọc lịch giao với khoảng thời gian đã chọn để có thể tính phần giờ bị cắt ở biên.
        var periodStart = fromDate?.Date ?? DateTime.MinValue;
        var periodEnd = toDate?.Date.AddDays(1) ?? DateTime.MaxValue;
        bookingsQuery = bookingsQuery.Where(l =>
            l.ThoiGianBatDau < periodEnd && l.ThoiGianKetThuc > periodStart);

        // Không tính lịch đã hủy vào số lượt sử dụng thực tế
        var validBookings = await bookingsQuery
            .Where(l => l.TrangThai != "Huy")
            .Select(l => new
            {
                l.MaLich,
                l.MaPhong,
                KyHieu = l.MaPhongNavigation.KyHieu,
                TenPhong = l.MaPhongNavigation.TenPhong,
                TenToa = l.MaPhongNavigation.MaToaNavigation.TenToa,
                l.ThoiGianBatDau,
                l.ThoiGianKetThuc,
                l.TrangThai
            })
            .ToListAsync();

        var totalBookings = validBookings.Count;
        var pendingRequests = validBookings.Count(l => l.TrangThai == "ChoDuyet");
        var approvedList = validBookings.Where(l => l.TrangThai == "DaDuyet").ToList();
        var approvedBookings = approvedList.Count;

        // Tính tỷ lệ sử dụng phòng:
        // Công thức: (Tổng số giờ của lịch DaDuyet) / (Số phòng hoạt động * Giờ mở cửa/ngày * Số ngày trong kỳ) * 100
        var caiDat = await _context.TbCaidats.AsNoTracking().FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        // Tổng số giờ mở cửa trong ngày của hệ thống
        var dailyHours = caiDat != null
            ? (caiDat.GioDongCua - caiDat.GioMoCua).TotalHours
            : 14.0;
        if (dailyHours <= 0) dailyHours = 14.0;

        int periodDays;
        if (fromDate.HasValue && toDate.HasValue && toDate.Value.Date >= fromDate.Value.Date)
        {
            periodDays = (toDate.Value.Date - fromDate.Value.Date).Days + 1;
        }
        else if (approvedList.Count > 0)
        {
            var minD = approvedList.Min(x => x.ThoiGianBatDau.Date);
            var maxD = approvedList.Max(x => x.ThoiGianBatDau.Date);
            periodDays = Math.Max(1, (maxD - minD).Days + 1);
        }
        else
        {
            periodDays = 30;
        }

        var totalApprovedHours = Math.Round(approvedList.Sum(x =>
        {
            var clippedStart = x.ThoiGianBatDau > periodStart ? x.ThoiGianBatDau : periodStart;
            var clippedEnd = x.ThoiGianKetThuc < periodEnd ? x.ThoiGianKetThuc : periodEnd;
            return Math.Max(0, (clippedEnd - clippedStart).TotalHours);
        }), 2);
        var totalAvailableHours = Math.Round(activeRooms * dailyHours * periodDays, 2);
        var utilizationRate = totalAvailableHours > 0
            ? Math.Round((totalApprovedHours / totalAvailableHours) * 100.0, 2)
            : 0.0;

        // Nhóm lượt đặt theo tuần hoặc tháng (không tính lịch đã hủy)
        List<TimelinePointDto> timeline;
        if (normalizedGroupBy == "week")
        {
            timeline = validBookings
                .GroupBy(l =>
                {
                    var weekStart = StartOfWeekMonday(l.ThoiGianBatDau);
                    return weekStart;
                })
                .OrderBy(g => g.Key)
                .Select(g => new TimelinePointDto
                {
                    Label = $"Tuần {ISOWeek.GetWeekOfYear(g.Key)}/{g.Key:yyyy}",
                    Count = g.Count()
                })
                .ToList();
        }
        else
        {
            timeline = validBookings
                .GroupBy(l => new { l.ThoiGianBatDau.Year, l.ThoiGianBatDau.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new TimelinePointDto
                {
                    Label = $"Tháng {g.Key.Month:00}/{g.Key.Year}",
                    Count = g.Count()
                })
                .ToList();
        }

        // Top phòng sử dụng nhiều nhất (không tính lịch đã hủy)
        var topRooms = validBookings
            .GroupBy(l => new { l.MaPhong, l.KyHieu, l.TenPhong, l.TenToa })
            .Select(g => new TopRoomUsageDto
            {
                MaPhong = g.Key.MaPhong,
                KyHieu = g.Key.KyHieu,
                TenPhong = g.Key.TenPhong,
                TenToa = g.Key.TenToa,
                BookingCount = g.Count(),
                ApprovedHours = Math.Round(g.Where(x => x.TrangThai == "DaDuyet").Sum(x => (x.ThoiGianKetThuc - x.ThoiGianBatDau).TotalHours), 2)
            })
            .OrderByDescending(r => r.BookingCount)
            .ThenByDescending(r => r.ApprovedHours)
            .Take(5)
            .ToList();

        return Ok(new AnalyticsOverviewDto
        {
            FromDate = fromDate,
            ToDate = toDate,
            MaToa = maToa,
            GroupBy = normalizedGroupBy,
            TotalAccounts = totalAccounts,
            TotalRooms = totalRooms,
            ActiveRooms = activeRooms,
            TotalBookings = totalBookings,
            PendingRequests = pendingRequests,
            ApprovedBookings = approvedBookings,
            TotalApprovedHours = totalApprovedHours,
            TotalAvailableHours = totalAvailableHours,
            UtilizationRatePercent = utilizationRate,
            UtilizationFormulaNote = $"Tỷ lệ sử dụng = Tổng giờ đã duyệt ({totalApprovedHours}h) / (Số phòng hoạt động {activeRooms} × {dailyHours}h/ngày × {periodDays} ngày = {totalAvailableHours}h) × 100%",
            Timeline = timeline,
            TopRooms = topRooms
        });
    }
}
