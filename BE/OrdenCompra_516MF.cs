using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class OrdenCompra_516MF
    {
        public OrdenCompra_516MF() { }

        public int id_516MF { get; set; }
        public string proveedor_516MF { get; set; }
        public DateTime fecha_516MF { get; set; }
        public bool recibido_516MF { get; set; }
        public bool pagado_516MF { get; set; }
    }
}