using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModelo
{
    public class DetallesPago
    {
        public int IdDetallePago { get; set; }
        public int Pago { get; set; }
        public int NotaPaga { get; set; }
        public double MontoNota { get; set; }
        public string Extra { get; set; }
    }
}
