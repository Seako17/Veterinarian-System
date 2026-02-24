using Servicios.Singleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF
{
    public class Evento_516MF
    {
        public string idEvento_516MF { get; set; }
        public string user_516MF { get; set; }
        public DateTime fecha_516MF { get; set; }
        public string modulo_516MF { get; set; }
        public string evento_516MF { get; set; }
        public int criticidad_516MF { get; set; }
        public Evento_516MF()
        {
            
        }
        public Evento_516MF(string id, string user, DateTime fecha, string modulo, string evento, int criticidad)
        {
            idEvento_516MF = id;
            user_516MF = user;
            fecha_516MF = fecha;
            modulo_516MF = modulo;
            evento_516MF = evento;
            criticidad_516MF = criticidad;
        }

        public static Evento_516MF GenerarEvento(Evento_516MF ultimo, int criticidad, string modulo, string evento)
        {
            int numero = 1;
            if (ultimo != null)
            {
                var partes = ultimo.idEvento_516MF.Split('-');
                var fecha = DateTime.ParseExact(partes[0], "yyyyMMdd", null);
                
                if (fecha.Date == DateTime.Now.Date)
                {
                    numero = int.Parse(partes[1]) + 1;
                }
            }

            string id = $"{DateTime.Now:yyyyMMdd}-{numero:D3}";
            var user = SessionManager_516MF.Instancia.User.Username_516MF;
            Evento_516MF e = new Evento_516MF(id, user, DateTime.Now, modulo, evento, criticidad);
            return e;
        }
    }
}