using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbPhongThietbi
    {
        public int MaPhong { get; set; }
        public int MaTb { get; set; }
        public int SoLuong { get; set; }

        public virtual TbPhong MaPhongNavigation { get; set; } = null!;
        public virtual TbThietbi MaTbNavigation { get; set; } = null!;
    }
}
