namespace SpaceBook.Web.Models;

public class NotificationItemDto
{
    public int MaTB { get; set; }
    public int MaND { get; set; }
    public int? MaLich { get; set; }
    public string NoiDung { get; set; } = null!;
    public bool DaDoc { get; set; }
    public DateTime NgayTao { get; set; }
}

public class NotificationsResponseDto
{
    public List<NotificationItemDto> Items { get; set; } = new();
    public int UnreadCount { get; set; }
}
