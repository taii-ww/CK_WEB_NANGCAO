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
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotificationsController(AppDbContext context)
    {
        _context = context;
    }

    private int? GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var userId) ? userId : null;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications([FromQuery] int take = 20)
    {
        var maNd = GetCurrentUserId();
        if (!maNd.HasValue) return Unauthorized();

        if (take < 1) take = 20;
        if (take > 50) take = 50;

        var unreadCount = await _context.TbThongbaos
            .AsNoTracking()
            .CountAsync(t => t.MaNd == maNd.Value && !t.DaDoc);

        var items = await _context.TbThongbaos
            .AsNoTracking()
            .Where(t => t.MaNd == maNd.Value)
            .OrderByDescending(t => t.NgayTao)
            .ThenByDescending(t => t.MaTb)
            .Take(take)
            .Select(t => new NotificationItemDto
            {
                MaTB = t.MaTb,
                MaND = t.MaNd,
                MaLich = t.MaLich,
                NoiDung = t.NoiDung,
                DaDoc = t.DaDoc,
                NgayTao = t.NgayTao
            })
            .ToListAsync();

        return Ok(new NotificationsResponseDto
        {
            Items = items,
            UnreadCount = unreadCount
        });
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var maNd = GetCurrentUserId();
        if (!maNd.HasValue) return Unauthorized();

        var unreadCount = await _context.TbThongbaos
            .AsNoTracking()
            .CountAsync(t => t.MaNd == maNd.Value && !t.DaDoc);

        return Ok(new { unreadCount });
    }

    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var maNd = GetCurrentUserId();
        if (!maNd.HasValue) return Unauthorized();

        var notification = await _context.TbThongbaos.FirstOrDefaultAsync(t => t.MaTb == id);
        if (notification == null)
            return NotFound(new { message = "Không tìm thấy thông báo." });

        if (notification.MaNd != maNd.Value)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Bạn không có quyền truy cập thông báo này." });

        if (!notification.DaDoc)
        {
            notification.DaDoc = true;
            await _context.SaveChangesAsync();
        }

        var unreadCount = await _context.TbThongbaos
            .AsNoTracking()
            .CountAsync(t => t.MaNd == maNd.Value && !t.DaDoc);

        return Ok(new { message = "Đã đánh dấu thông báo đã đọc.", unreadCount });
    }
}
