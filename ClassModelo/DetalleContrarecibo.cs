using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModelo
{
    public class DetalleContrarecibo
    {
        public int IdDetalleContrar { get; set; }
        public int ContraRecibo { get; set; }
        public int Nota { get; set; }
        public double Total { get; set; }
        public short Pagada { get; set; }
        public string Extra { get; set; }
    }
}
