using System.ComponentModel.DataAnnotations;

namespace SpaceBook.Web.Models;

public class SettingsViewModel
{
    [Required(ErrorMessage = "Số ngày đặt trước tối đa là bắt buộc.")]
    [Range(1, 365, ErrorMessage = "Số ngày đặt trước tối đa phải từ 1 đến 365 ngày.")]
    public int SoNgayDatTruocToiDa { get; set; } = 30;

    [Required(ErrorMessage = "Thời gian hủy trước là bắt buộc.")]
    [Range(0, 168, ErrorMessage = "Thời gian hủy trước phải từ 0 đến 168 giờ.")]
    public int SoGioHuyTruoc { get; set; } = 2;

    [Required(ErrorMessage = "Giờ mở cửa là bắt buộc.")]
    public string GioMoCua { get; set; } = "07:00";

    [Required(ErrorMessage = "Giờ đóng cửa là bắt buộc.")]
    public string GioDongCua { get; set; } = "21:00";

    public bool GuiThongBaoDuyet { get; set; } = true;
}
