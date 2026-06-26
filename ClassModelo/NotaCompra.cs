using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModelo
{
    public class NotaCompra
    {
        public int IdNotaCompra { get; set; }
        public string NumeroNota { get; set; }
        public DateTime Fecha { get; set; }
        public int Obra { get; set; }
        public int Proveedor { get; set; }
        public string Extra { get; set; }
    }
}
