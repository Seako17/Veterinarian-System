using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Consulta_516MF
    {
        public Consulta_516MF() { }

        public Consulta_516MF(string cliente, int m, string motivo, DateOnly fecha, bool b)
        {
            Cliente_516MF = cliente;
            Mascota_516MF = m;
            Motivo_516MF = motivo;
            Fecha_516MF = fecha;
            Atendido_516MF = b;
        }
        public int NroConsulta_516MF { get; set; }
        public string Cliente_516MF { get; set; }
        public int Mascota_516MF { get; set; }
        public string Motivo_516MF { get; set; }
        public DateOnly Fecha_516MF { get; set; }
        public bool Atendido_516MF { get; set; }
    }
}