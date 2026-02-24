using DAL_516MF;
using Servicios_516MF.Composite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLPermiso_516MF
    {
        DALPerfil_516MF _dal;
        public BLLPermiso_516MF()
        {
            _dal = new DALPerfil_516MF();
        }

        public List<Patente_516MF> ObtenerTodos_516MF()
        {
            return _dal.ObtenerPermisos();
        }
    }
}
