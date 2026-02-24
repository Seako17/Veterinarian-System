using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Producto_516MF
    {
        public Producto_516MF() { }
        public Producto_516MF(string codigo, string nombre, decimal precio, int cantidad, string tipo)
        {
            codProducto_516MF = codigo;
            nombreProducto_516MF = nombre;
            precioProducto_516MF = precio;
            cantidadProducto_516MF = cantidad;
            tipoProducto_516MF = tipo;
        }
        public string codProducto_516MF { get; set; }
        public string nombreProducto_516MF  { get; set; }
        public decimal precioProducto_516MF { get; set; }
        public int cantidadProducto_516MF { get; set; }
        public string tipoProducto_516MF { get; set; }
    }
}