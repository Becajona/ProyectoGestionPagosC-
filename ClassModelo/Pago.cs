using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModelo
{
    public class Pago
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; }
        public string FormaPago { get; set; }
        public double MontoPago { get; set; }
        public string Extra { get; set; }
    }
}
