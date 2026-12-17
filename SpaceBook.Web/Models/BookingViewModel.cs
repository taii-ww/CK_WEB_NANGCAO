using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SpaceBook.Web.Models;

public class BookingViewModel : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng.")]
    public int MaPhong { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày sử dụng.")]
    [DataType(DataType.Date)]
    public DateTime? NgaySuDung { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ bắt đầu.")]
    public TimeSpan? GioBatDau { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ kết thúc.")]
    public TimeSpan? GioKetThuc { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Số người phải lớn hơn 0.")]
    public int SoNguoi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mục đích sử dụng.")]
    [StringLength(500)]
    public string MucDich { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? GhiChu { get; set; }

    [BindNever]
    public PhongDto? Phong { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!NgaySuDung.HasValue || !GioBatDau.HasValue || !GioKetThuc.HasValue)
            yield break;

        var start = NgaySuDung.Value.Date + GioBatDau.Value;
        var end = NgaySuDung.Value.Date + GioKetThuc.Value;
        if (GioBatDau.Value < TimeSpan.Zero || GioBatDau.Value >= TimeSpan.FromDays(1) ||
            GioKetThuc.Value < TimeSpan.Zero || GioKetThuc.Value >= TimeSpan.FromDays(1))
            yield return new ValidationResult("Giờ không hợp lệ.", new[] { nameof(GioBatDau), nameof(GioKetThuc) });
        else if (start >= end)
            yield return new ValidationResult("Giờ kết thúc phải sau giờ bắt đầu.", new[] { nameof(GioKetThuc) });
        else if (start <= DateTime.Now)
            yield return new ValidationResult("Thời gian bắt đầu phải ở tương lai.", new[] { nameof(GioBatDau) });
    }
}
