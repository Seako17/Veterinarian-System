using BE_516MF;
using DAL_516MF;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLDV_516MF
    {
        DALDV_516MF _dal;
        public BLLDV_516MF()
        {
            _dal = new DALDV_516MF();
        }

        public void Guardar_516MF(string tabla)
        {
            string vertical = _dal.CalcularVertical(tabla);
            string horizontal = _dal.CalcularHorizontal(tabla);
            DigitoVerificadror_516MF dv = new DigitoVerificadror_516MF
            {
                nombreTabla_516MF = tabla,
                dvH_516MF = horizontal,
                dvV_516MF = vertical
            };
            _dal.Guardar(dv);
        }

        public List<string> Comparar_516MF()
        {
            List<string> lista = new List<string>();
            foreach (var item in _dal.ObtenerTodos())
            {
                if (_dal.CalcularHorizontal(item.nombreTabla_516MF) != item.dvH_516MF || _dal.CalcularVertical(item.nombreTabla_516MF) != item.dvV_516MF)
                {
                    lista.Add(item.nombreTabla_516MF);
                }
            }
            return lista;
        }

        public List<DigitoVerificadror_516MF> ObtenerTodos_516MF()
        {
            return _dal.ObtenerTodos();
        }
    }
}