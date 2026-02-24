using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Mascota_516MF
    {
        public Mascota_516MF() { }
            
        public Mascota_516MF(string nombre, string especie, string raza, string sexo, string dueño)
        {
            Nombre_516MF = nombre;
            Especie_516MF = especie;
            Raza_516MF = raza;
            Sexo_516MF = sexo;
            Dueño_516MF = dueño;
        }

        public string Dueño_516MF { get; set; }
        public string Nombre_516MF { get; set; }
        public string Especie_516MF { get; set; }
        public string Raza_516MF { get; set; }
        public string Sexo_516MF { get; set; }
        public int NroMascota_516MF { get; set; }
    }
}