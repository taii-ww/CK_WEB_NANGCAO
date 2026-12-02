using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbNguoidung
    {
        public TbNguoidung()
        {
            TbLichdats = new HashSet<TbLichdat>();
            TbLichsuduyets = new HashSet<TbLichsuduyet>();
            TbThongbaos = new HashSet<TbThongbao>();
        }

        public int MaNd { get; set; }
        public string TenNd { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MatKhauHash { get; set; } = null!;
        public string VaiTro { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
        public string? DienThoai { get; set; }
        public string? MaDinhDanh { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual ICollection<TbLichdat> TbLichdats { get; set; }
        public virtual ICollection<TbLichsuduyet> TbLichsuduyets { get; set; }
        public virtual ICollection<TbThongbao> TbThongbaos { get; set; }
    }
}
