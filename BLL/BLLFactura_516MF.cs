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
    public class BLLFactura_516MF
    {
        DALFactura_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLFactura_516MF()
        {
            _dal = new DALFactura_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        public void CrearFactura_516MF(Factura_516MF factura)
        {
            _dal.GenerarFactura(factura);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 2, "Ventas", "Generar factura");
            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Factura_516MF");
            _bllDV.Guardar_516MF("Atencion_516MF");
        }

        public List<Factura_516MF> ObtenerFacturas_516MF()
        {
            return _dal.ObtenerFacturas();
        }

        public void CrearFacturaCompra_516MF(FacturaCompra_516MF factura)
        {
            _dal.GenerarFacturaCompra(factura);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("FacturaCompra_516MF");
        }

        public List<FacturaCompra_516MF> ObtenerFacturasC_516MF()
        {
            return _dal.TodasFactCompra();
        }
    }
}