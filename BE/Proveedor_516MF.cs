using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_516MF
{
    [Serializable]
    public class Proveedor_516MF
    {
        public string CUIT_516MF { get; set; }
        public string razonSocial_516MF { get; set; }
        public string Telefono_516MF { get; set; }
        public string Email_516MF { get; set; }
        public bool activo_516MF { get; set; }

        public Proveedor_516MF()
        {
            
        }
    }
}
