using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class ProductoC_516MF
    {
        public ProductoC_516MF()
        {
            
        }
        public int id_516MF { get; set; }   
        public string codProducto_516MF { get; set; }
        public string nombreProducto_516MF { get; set; }
        public decimal precioProducto_516MF { get; set; }
        public int cantidadProducto_516MF { get; set; }
        public string tipoProducto_516MF { get; set; }
        public DateTime fechaCambio_516MF { get; set; }
        public bool activo_516MF { get; set; }
    }
}
