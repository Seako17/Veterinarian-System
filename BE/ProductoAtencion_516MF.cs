using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class ProductoAtencion_516MF
    {
        public int NroAtencion_516MF { get; set; }
        public string codProducto_516MF { get; set; }
        public int cantidad_516MF { get; set; }
        public ProductoAtencion_516MF() { }
        public ProductoAtencion_516MF(int atencion, string producto, int cantidad)
        {
            NroAtencion_516MF = atencion;
            codProducto_516MF = producto;
            cantidad_516MF = cantidad;
        }
    }
}