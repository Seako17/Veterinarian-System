using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Cliente_516MF
    {
        public Cliente_516MF() { }
        public Cliente_516MF(string dni, string nombre, string apellido, string email, int telefono)
        {
            DNI_516MF = dni;
            Nombre_516MF = nombre;
            Apellido_516MF = apellido;
            Email_516MF = email;
            Telefono_516MF = telefono;
        }
        public string DNI_516MF { get; set; }
        public string Nombre_516MF { get; set; }
        public string Apellido_516MF { get; set; }
        public string Email_516MF { get; set; }
        public int Telefono_516MF { get; set; }

        public override string ToString()
        {
            return $"{Nombre_516MF} {Apellido_516MF}";
        }
    }
}