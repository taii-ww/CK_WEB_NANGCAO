using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbToanha
    {
        public TbToanha()
        {
            TbPhongs = new HashSet<TbPhong>();
        }

        public int MaToa { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenToa { get; set; } = null!;
        public string? DiaChi { get; set; }
        public int? SoTang { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhong> TbPhongs { get; set; }
    }
}
