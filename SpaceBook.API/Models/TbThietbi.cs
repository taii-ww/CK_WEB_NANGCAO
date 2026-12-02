using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbThietbi
    {
        public TbThietbi()
        {
            TbPhongThietbis = new HashSet<TbPhongThietbi>();
        }

        public int MaTb { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenTb { get; set; } = null!;
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhongThietbi> TbPhongThietbis { get; set; }
    }
}
