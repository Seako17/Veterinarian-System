using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Cotizacion_516MF
    {
        public int nroSolicitud_516MF { get; set; }
        public string cuit_516MF { get; set; }
        public string codProducto_516MF { get; set; }
        public DateTime fecha_516MF { get; set; } = DateTime.Now;
        public Cotizacion_516MF()
        {
            
        }
    }
}