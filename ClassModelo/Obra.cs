using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModelo
{
    public class Obra
    {
        public int IdObra { get; set; }
        public string NombreObra { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public string Dueño { get; set; }
        public string Responsable { get; set; }
        public string TelefonoResp { get; set; }
        public string CorreoResp { get; set; }
    }
}
