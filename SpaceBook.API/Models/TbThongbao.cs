using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbThongbao
    {
        public int MaTb { get; set; }
        public int MaNd { get; set; }
        public int? MaLich { get; set; }
        public string NoiDung { get; set; } = null!;
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual TbLichdat? MaLichNavigation { get; set; }
        public virtual TbNguoidung MaNdNavigation { get; set; } = null!;
    }
}
