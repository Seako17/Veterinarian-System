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
    public class BLLOrdenCompra_516MF
    {
        DALOrdenCompra_516MF dal; BLLEvento_516MF bllEvento = new BLLEvento_516MF(); 
        public BLLOrdenCompra_516MF()
        {
            dal = new DALOrdenCompra_516MF(); 
        }

        public void Generar_516MF(string proveedor, List<ProductoOrden_516MF> productos)
        {
            dal.Guardar(proveedor, productos);
            Evento_516MF evento = Evento_516MF.GenerarEvento(bllEvento.UltimoEvento_516MF(), 2, "Compras", "Generar orden de compra");
            bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("OrdenCompra_516MF");
            _bllDV.Guardar_516MF("ProductoOrden_516MF");
        }

        public List<OrdenCompra_516MF> ObtenerTodos_516MF()
        {
            return dal.Todos();
        }

        public void Pagar_516MF(OrdenCompra_516MF orden)
        {
            BLLFactura_516MF bllFactura = new BLLFactura_516MF();
            dal.Pagar(orden);
            Evento_516MF evento = Evento_516MF.GenerarEvento(bllEvento.UltimoEvento_516MF(), 2, "Compras", "Pagar orden de compra");
            bllEvento.GuardarEvento_516MF(evento);
            var productos = dal.ObtenerProductosDeOrden(orden.id_516MF);
            var total = 0m;
            foreach ( var p in productos )
            {
                total += p.precio_516MF * p.cantidad_516MF;
            }
            FacturaCompra_516MF f = new FacturaCompra_516MF
            {
                nroOrden_516MF = orden.id_516MF,
                total_516MF = total,
                fecha_516MF = DateOnly.FromDateTime(DateTime.Now)
            };

            bllFactura.CrearFacturaCompra_516MF(f);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("OrdenCompra_516MF");
        }

        public void Recibir_516MF(OrdenCompra_516MF pedido) 
        {
            BLLProducto_516MF bllProd = new BLLProducto_516MF();
            dal.Actualizar(pedido);
            var productos = dal.ObtenerProductosDeOrden(pedido.id_516MF);
            foreach(var p in productos)
            {
                bllProd.ActualizarStock_516MF(p.codProducto_516MF, p.cantidad_516MF);
            }
            Evento_516MF evento = Evento_516MF.GenerarEvento(bllEvento.UltimoEvento_516MF(), 4, "Compras", "Registrar recepción");
            bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("OrdenCompra_516MF");
        }

        public List<ProductoOrden_516MF> Prod_Orden_516MF(OrdenCompra_516MF orden)
        {
            return dal.ObtenerProductosDeOrden(orden.id_516MF);
        }
    }
}