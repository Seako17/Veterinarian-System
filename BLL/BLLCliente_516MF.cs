using BE_516MF;
using DAL_516MF;
using Servicios;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLCliente_516MF
    {
        DALCliente_516MF _dal; BLLEvento_516MF _bllEvento;

        public BLLCliente_516MF()
        {
            _dal = new DALCliente_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        private bool IsNullOrWhiteSpace(string[] strings)
        {
            foreach (string s in strings)
            {
                if (string.IsNullOrWhiteSpace(s)) return true;
            }
            return false;
        }

        public void CargarCliente_516MF(string dni, string nombre, string apellido, string email, string tel)
        {
            string[] strings = [nombre, apellido, email];

            if (!Regex.IsMatch(dni, @"\d{8}$") || ObtenerClientes_516MF().Any(x => x.DNI_516MF == dni)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.dniInvalido"));

            if (IsNullOrWhiteSpace(strings)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
            
            var telefono = Convert.ToInt32(tel);
            if (ObtenerClientes_516MF().Any(x => x.Telefono_516MF == telefono)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.telDuplicado"));

            var mail = Encriptacion_516MF.EncriptarAES_516MF(email);
            
            Cliente_516MF cliente = new Cliente_516MF(dni, nombre, apellido, mail, telefono);

            _dal.CargarCliente(cliente);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 4, "Maestros", "Cargar cliente");
            _bllEvento.GuardarEvento_516MF(evento);

            BLLDV_516MF _bllDV = new BLLDV_516MF();
            _bllDV.Guardar_516MF("Cliente_516MF");
        }

        public IList<Cliente_516MF> ObtenerClientes_516MF()
        {
            return _dal.GetAll();
        }
    }
}
