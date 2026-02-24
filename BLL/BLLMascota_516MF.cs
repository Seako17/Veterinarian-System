using BE_516MF;
using DAL_516MF;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLMascota_516MF
    {
        DALMascota_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLMascota_516MF()
        {
            _dal = new DALMascota_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        private bool IsNullOrWhiteSpace(string[] strings)
        {
            foreach (string s in strings)
            {
                if (string.IsNullOrWhiteSpace(s)) return true;
            }
            return false;
        }

        public void CargarMascota_516MF(Cliente_516MF c, string nombre, string especie, string raza, string sexo)
        {
            string[] strings = [especie, raza, sexo, nombre];
            if (IsNullOrWhiteSpace(strings)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
            if(c is null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectUser"));

            Mascota_516MF m = new Mascota_516MF(nombre, especie, raza, sexo, c.DNI_516MF);
            _dal.CargarMascota(m);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 5, "Maestros", "Cargar mascota");
            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Mascota_516MF");
        }

        public List<Mascota_516MF> ObtenerMascotas_516MF()
        {
            return _dal.GetAll();
        }
    }
}