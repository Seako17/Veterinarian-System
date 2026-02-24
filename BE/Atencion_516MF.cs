using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    public class Atencion_516MF
    {
        public int NroAtencion_516MF { get; set; }
        public int NroConsulta_516MF { get; set; }
        public string Diagnostico_516MF { get; set; }
        public string Observaciones_516MF { get; set; }
        public bool Cobrado_516MF { get; set; }
        public Atencion_516MF() { }
        public Atencion_516MF(int consulta, string observaciones, string tratamiento)
        {
            NroConsulta_516MF = consulta;
            Observaciones_516MF = observaciones;
            Diagnostico_516MF = tratamiento;
            Cobrado_516MF = false;
        }
    }
}