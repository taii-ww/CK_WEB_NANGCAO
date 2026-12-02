using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLoaiphong
    {
        public TbLoaiphong()
        {
            TbPhongs = new HashSet<TbPhong>();
        }

        public int MaLoai { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenLoai { get; set; } = null!;
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhong> TbPhongs { get; set; }
    }
}
