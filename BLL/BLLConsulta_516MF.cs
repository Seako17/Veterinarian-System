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
    public class BLLConsulta_516MF
    {
        DALConsulta_516MF _dal; BLLEvento_516MF _bllEvento;

        public BLLConsulta_516MF()
        {
            _dal = new DALConsulta_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        public List<Consulta_516MF> GetAll_516MF()
        {
            return _dal.GetAll();
        }

        public void CrearConsulta_516MF(string dni, int nroMascota, string motivo, DateOnly fecha, bool b)
        {
            Consulta_516MF consulta = new Consulta_516MF(dni, nroMascota, motivo, fecha, b);
            _dal.CargarConsulta(consulta);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 5, "Atencion", "Generar consulta");
            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Consulta_516MF");
        }

        public void Actualizar(Consulta_516MF c)
        {
            c.Atendido_516MF = true;
            _dal.Actualizar(c);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Consulta_516MF");
        }
    }
}