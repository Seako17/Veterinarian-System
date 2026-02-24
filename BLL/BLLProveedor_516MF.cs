using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE_516MF;
using DAL_516MF;
using Servicios.Singleton;
using Servicios_516MF;

namespace BLL_516MF
{
    public class BLLProveedor_516MF
    {
        DALProveedor_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLProveedor_516MF()
        {
            _dal = new DALProveedor_516MF(); _bllEvento = new BLLEvento_516MF();
        }
        public void CargarProveedor_516MF(string CUIT, string RazonSocial, string Telefono, string Email)
        {
            if (ObtenerProveedores().Any(x => x.CUIT_516MF == CUIT || x.razonSocial_516MF == RazonSocial || x.Telefono_516MF == Telefono || x.Email_516MF == Email))
            {
                throw new Exception("Algunos datos podrían ser inválidos");
            }
            Proveedor_516MF p = new Proveedor_516MF();
            p.CUIT_516MF = CUIT;
            p.razonSocial_516MF = RazonSocial;
            p.Telefono_516MF = Telefono;
            p.Email_516MF = Email;

            _dal.CargarProveedor(p);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 4, "Maestros", "Registrar proveedor");

            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Proveedor_516MF");
            _bllDV.Guardar_516MF("ProdProveedor_516MF");
        }

        public void EliminarProveedor_516MF(Proveedor_516MF proveedor)
        {
            _dal.EliminarProveedor(proveedor);
            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Proveedor_516MF");
        }

        public List<Proveedor_516MF> ObtenerProveedores()
        {
            return _dal.ObtenerTodos();
        }
    }
}
