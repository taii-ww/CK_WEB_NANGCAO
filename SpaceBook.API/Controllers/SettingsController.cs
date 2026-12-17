using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.DTOs;
using SpaceBook.API.Models;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SettingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SettingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var caiDat = await _context.TbCaidats
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.MaCaiDat == 1);

        if (caiDat == null)
        {
            return Ok(new CaiDatDto
            {
                SoNgayDatTruocToiDa = 30,
                SoGioHuyTruoc = 2,
                GioMoCua = "07:00",
                GioDongCua = "21:00",
                GuiThongBaoDuyet = true
            });
        }

        return Ok(new CaiDatDto
        {
            SoNgayDatTruocToiDa = caiDat.SoNgayDatTruocToiDa,
            SoGioHuyTruoc = caiDat.SoGioHuyTruoc,
            GioMoCua = caiDat.GioMoCua.ToString(@"hh\:mm"),
            GioDongCua = caiDat.GioDongCua.ToString(@"hh\:mm"),
            GuiThongBaoDuyet = caiDat.GuiThongBaoDuyet
        });
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] CaiDatDto dto)
    {
        if (!TimeSpan.TryParse(dto.GioMoCua, out var openTime) ||
            !TimeSpan.TryParse(dto.GioDongCua, out var closeTime))
        {
            return BadRequest(new { message = "Định dạng giờ mở cửa hoặc giờ đóng cửa không hợp lệ (HH:mm)." });
        }

        if (openTime < TimeSpan.Zero || openTime >= TimeSpan.FromDays(1) ||
            closeTime < TimeSpan.Zero || closeTime >= TimeSpan.FromDays(1))
        {
            return BadRequest(new { message = "Giờ mở cửa và giờ đóng cửa phải nằm trong khoảng 00:00 đến 23:59." });
        }

        if (openTime >= closeTime)
        {
            return BadRequest(new { message = "Giờ mở cửa phải nhỏ hơn giờ đóng cửa." });
        }

        var caiDat = await _context.TbCaidats.FirstOrDefaultAsync(c => c.MaCaiDat == 1);
        if (caiDat == null)
        {
            caiDat = new TbCaidat
            {
                MaCaiDat = 1,
                SoNgayDatTruocToiDa = dto.SoNgayDatTruocToiDa,
                SoGioHuyTruoc = dto.SoGioHuyTruoc,
                GioMoCua = openTime,
                GioDongCua = closeTime,
                GuiThongBaoDuyet = dto.GuiThongBaoDuyet
            };
            _context.TbCaidats.Add(caiDat);
        }
        else
        {
            caiDat.SoNgayDatTruocToiDa = dto.SoNgayDatTruocToiDa;
            caiDat.SoGioHuyTruoc = dto.SoGioHuyTruoc;
            caiDat.GioMoCua = openTime;
            caiDat.GioDongCua = closeTime;
            caiDat.GuiThongBaoDuyet = dto.GuiThongBaoDuyet;
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Lưu cài đặt hệ thống thành công." });
    }
}
