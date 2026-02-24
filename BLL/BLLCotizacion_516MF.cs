using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE_516MF;
using DAL_516MF;

namespace BLL_516MF
{
    public class BLLCotizacion_516MF
    {
        DALCotizacion_516MF _dal;
        public BLLCotizacion_516MF()
        {
            _dal = new DALCotizacion_516MF();
        }

        public List<Cotizacion_516MF> ObtenerTodos_516MF()
        {
            return _dal.ObtenerTodos();
        }

        public void Guardar_516MF(Cotizacion_516MF c)
        {
            _dal.Guardar(c);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("SolicitudCotizacion_516MF");
        }
    }
}