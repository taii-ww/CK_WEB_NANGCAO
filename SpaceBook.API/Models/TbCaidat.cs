using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbCaidat
    {
        public byte MaCaiDat { get; set; }
        public int SoNgayDatTruocToiDa { get; set; }
        public int SoGioHuyTruoc { get; set; }
        public TimeSpan GioMoCua { get; set; }
        public TimeSpan GioDongCua { get; set; }
        public bool GuiThongBaoDuyet { get; set; }
    }
}
