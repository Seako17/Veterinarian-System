using DAL_516MF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE_516MF;
using Servicios_516MF;

namespace BLL_516MF
{
    public class BLLEvento_516MF
    {
        DALEvento_516MF _dal;
        public BLLEvento_516MF()
        {
            _dal = new DALEvento_516MF();
        }

        public List<Evento_516MF> ObtenerTodos_516MF()
        {
            return _dal.TraerTodos();
        }

        public void GuardarEvento_516MF(Evento_516MF evento)
        {
            _dal.Guardar(evento);
        }

        public Evento_516MF UltimoEvento_516MF()
        {
            return _dal.TraerUltimo();
        }
    }
}
