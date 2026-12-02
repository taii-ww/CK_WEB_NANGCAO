using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLichdat
    {
        public TbLichdat()
        {
            TbLichsuduyets = new HashSet<TbLichsuduyet>();
            TbThongbaos = new HashSet<TbThongbao>();
        }

        public int MaLich { get; set; }
        public int MaPhong { get; set; }
        public int MaNd { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public int SoNguoi { get; set; }
        public string MucDich { get; set; } = null!;
        public string? GhiChu { get; set; }
        public string TrangThai { get; set; } = null!;
        public string? LyDoTuChoi { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual TbNguoidung MaNdNavigation { get; set; } = null!;
        public virtual TbPhong MaPhongNavigation { get; set; } = null!;
        public virtual ICollection<TbLichsuduyet> TbLichsuduyets { get; set; }
        public virtual ICollection<TbThongbao> TbThongbaos { get; set; }
    }
}
