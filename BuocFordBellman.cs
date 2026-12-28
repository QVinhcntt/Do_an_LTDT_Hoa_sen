using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTDT_demo
{
    public class BuocFordBellman
    {
        public int BuocK { get; set; }
        public Dictionary<string, (decimal? ChiPhi, string DinhTruoc)> TrangThai { get; set; } = new Dictionary<string, (decimal?, string)>();
    }
}
