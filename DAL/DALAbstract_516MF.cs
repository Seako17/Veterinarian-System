using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public abstract class DALAbstract_516MF
    {
        public static string conn;

        static DALAbstract_516MF()
        {
            GestionIdioma_516MF.CargaLenguaje_516MF("Conexion");
            conn = $"Data Source={GestionIdioma_516MF.Get_516MF("ConexionString")};Initial Catalog=ProyectoIS;Integrated Security=True;Trust Server Certificate=True";
            //conn = "Data Source=.;Initial Catalog=ProyectoIS;Integrated Security=True;Trust Server Certificate=True";
        }
    }
}