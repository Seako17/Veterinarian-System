using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Factura_516MF
    {
        public Factura_516MF() { }
        public Factura_516MF(int atencion, decimal total, DateOnly fecha, string metodo)
        {
            Atencion_516MF = atencion;
            totalCobrado_516MF = total;
            fechaCobro_516MF = fecha;
            metodoPago_516MF = metodo;
        }
        public int NroFactura_516MF { get; set; }
        public int Atencion_516MF { get; set; }
        public decimal totalCobrado_516MF { get; set; }
        public DateOnly fechaCobro_516MF { get; set; }
        public string metodoPago_516MF { get; set; }
    }
}