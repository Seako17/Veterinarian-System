using BE_516MF;
using DAL_516MF;
using Servicios_516MF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLProducto_516MF
    {
        DALProducto_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLProducto_516MF()
        {
            _dal = new DALProducto_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        public List<Producto_516MF> ObtenerProductos_516MF()
        {
            return _dal.GetAll();
        }

        public void CargarProducto_516MF(string codigo, string nombre, decimal precio, int cantidad, string tipo)
        {
            Producto_516MF p = new Producto_516MF(codigo, nombre, precio, cantidad, tipo);
            _dal.CargarProducto(p);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 3, "Maestros", "Cargar producto");
            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Producto_516MF");
            _bllDV.Guardar_516MF("ProdProveedor_516MF");
        }

        public List<ProductoC_516MF> TodosProductosC_516MF()
        {
            return _dal.ProductosC();
        }

        public void ActualizarStock_516MF(string codProducto, int cantidad)
        {
            _dal.ActualizarStock(codProducto, cantidad);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Producto_516MF");
        }

        public void ActualizarPrecio_516MF(string codProducto, decimal precio)
        {
            _dal.ActualizarPrecio(codProducto, precio);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Producto_516MF");
        }

        public void ActivarVersion_516MF(string id, string cod)
        {
            _dal.ActivarProductoC(id, cod);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Producto_516MF");
        }

        public List<Proveedor_516MF> prodProv_516MF(Producto_516MF p)
        {
            return _dal.prodProveedor(p);
        }

    }
}