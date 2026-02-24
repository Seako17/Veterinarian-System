using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Singleton
{
    public class SessionManager_516MF
    {
        private static SessionManager_516MF _instancia;
        private static Object _lock = new Object();

        public string Idioma_516MF;
        private Usuario_516MF _user;

        public Usuario_516MF User
        {
            get { return _user; }
        }

        public static SessionManager_516MF Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                    {
                        _instancia = new SessionManager_516MF();
                    }
                }
                return _instancia;
            }
        }

        private SessionManager_516MF() { }

        // Métodos de sesión
        public void Login_516MF(Usuario_516MF usuario)
        {
            _user = usuario;
        }

        public void Logout_516MF()
        {
            _user = null;
        }

        public bool Logueado_516MF()
        {
            return _user != null;
        }
    }
}
