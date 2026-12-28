using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTDT_demo
{
    public class Canh
    {
        public Dinh dinhDau { get; set; }
        public Dinh dinhCuoi { get; set; }
        public decimal trongSo { get; set; }
        public Canh(Dinh dd, Dinh dc, decimal ts)
        {
            dinhDau = dd;
            dinhCuoi = dc;
            trongSo = ts;
        }
    }
}
