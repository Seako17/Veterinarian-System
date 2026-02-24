using BE_516MF;
using DAL_516MF;
using Servicios_516MF;

namespace BLL_516MF
{
    public class BLLAtencion_516MF
    {
        DALAtencion_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLAtencion_516MF()
        {
            _dal = new DALAtencion_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        public void CrearAtencion_516MF(Atencion_516MF atencion, List<ProductoAtencion_516MF> productos)
        {

            _dal.CargarAtencion(atencion, productos);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 3, "Atenciones", "Atender");
            _bllEvento.GuardarEvento_516MF(evento);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Atencion_516MF");
            _bllDV.Guardar_516MF("ProductoAtencion_516MF");
            _bllDV.Guardar_516MF("Producto_516MF");
        }

        public List<Atencion_516MF> ObtenerAtencion_516MF()
        {
            return _dal.GetAll();
        }

        public List<ProductoAtencion_516MF> ObtenerProductosAtencion_516MF(Atencion_516MF atencion)
        {
            return _dal.ObtenerProductosAtencion(atencion);
        }

        public void EliminarProdAtencion_516MF(ProductoAtencion_516MF p)
        {
            _dal.EliminarProdAtencion(p);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Producto_516MF");
            _bllDV.Guardar_516MF("ProductoAtencion_516MF");
        }

        public void AgregarProducto_516MF(ProductoAtencion_516MF producto)
        {
            _dal.AgregarProductoAtencion(producto);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("ProductoAtencion_516MF");
            _bllDV.Guardar_516MF("Producto_516MF");
        }

        public void ActualizarProductoAtencion(int cantidad, ProductoAtencion_516MF p)
        {
            p.cantidad_516MF = cantidad;
            _dal.ActualizarProductoAtencion(p);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("ProductoAtencion_516MF");
            _bllDV.Guardar_516MF("Producto_516MF");
        }
    }
}