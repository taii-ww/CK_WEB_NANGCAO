using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLichsuduyet
    {
        public int MaLog { get; set; }
        public int MaLich { get; set; }
        public int MaAdmin { get; set; }
        public DateTime ThoiGianDuyet { get; set; }
        public string HanhDong { get; set; } = null!;
        public string? GhiChu { get; set; }

        public virtual TbNguoidung MaAdminNavigation { get; set; } = null!;
        public virtual TbLichdat MaLichNavigation { get; set; } = null!;
    }
}
