using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbPhong
    {
        public TbPhong()
        {
            TbLichdats = new HashSet<TbLichdat>();
            TbPhongThietbis = new HashSet<TbPhongThietbi>();
        }

        public int MaPhong { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenPhong { get; set; } = null!;
        public int MaToa { get; set; }
        public int MaLoai { get; set; }
        public int? Tang { get; set; }
        public int SucChua { get; set; }
        public string? MoTa { get; set; }
        public string? HinhAnhUrl { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual TbLoaiphong MaLoaiNavigation { get; set; } = null!;
        public virtual TbToanha MaToaNavigation { get; set; } = null!;
        public virtual ICollection<TbLichdat> TbLichdats { get; set; }
        public virtual ICollection<TbPhongThietbi> TbPhongThietbis { get; set; }
    }
}
