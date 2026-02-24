using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios
{
    public class Usuario_516MF
    {
        public string DNI_516MF { get; set; }
        public string Nombre_516MF { get; set; }
        public string Apellido_516MF { get; set; }
        public string Email_516MF { get; set; }
        public string Username_516MF { get; set; }
        public string Contraseña_516MF { get; set; }
        public string Rol_516MF { get; set; }
        public bool Bloqueado_516MF { get; set; }
        public bool Activo_516MF { get; set; }
        public int LoginTry_516MF { get; set; }
        public DateTime ultimoIntento_516MF { get; set; }
        public string Idioma_516MF { get; set; }

        public int Perfil_516MF { get; set; }

        public Usuario_516MF()
        {
            
        }
        public Usuario_516MF(object[] datos)
        {
            Email_516MF = datos[0].ToString();
            Contraseña_516MF = datos[1].ToString();
            Rol_516MF = datos[2].ToString();
        }

        public override string ToString()
        {
            return Email_516MF;
        }
    }
}