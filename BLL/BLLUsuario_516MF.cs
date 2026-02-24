using BLL_516MF;
using DAL;
using Servicios;
using Servicios.Singleton;
using Servicios_516MF;
using Servicios_516MF.Composite;
using Servicios_516MF.Observer;

namespace BLL
{
    public class BLLUsuario_516MF
    {
        DALUsuario_516MF _dal; BLLEvento_516MF _bllEvento;
        public BLLUsuario_516MF()
        {
            _dal = new DALUsuario_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        #region "Métodos usuarios"
        public void Login_0516MF(string username, string password)
        {

            if (SessionManager_516MF.Instancia.Logueado_516MF()) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.yaHaySesion"));

            var user = _dal.GetAll().Where(u => u.Username_516MF.Equals(username)).FirstOrDefault();
            if (user == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.usuarioNoEncontrado"));

            if (user.Bloqueado_516MF == true) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.usuarioBloqueado"));
            if (user.Activo_516MF == false) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.usuarioInactivo"));

            if (user.ultimoIntento_516MF != null && (DateTime.Now - user.ultimoIntento_516MF).TotalHours >= 3)
            {
                user.LoginTry_516MF = 0;
                _dal.Actualizar(user);
            }

            if (!Encriptacion_516MF.Hashear_SHA256(password).Equals(user.Contraseña_516MF))
            {
                user.LoginTry_516MF++;
                user.ultimoIntento_516MF = DateTime.Now;

                if (user.LoginTry_516MF == 3)
                {
                    user.Bloqueado_516MF = true;
                    user.LoginTry_516MF = 0;
                    _dal.Bloquear(user);
                }
                else { _dal.Actualizar(user); }

                throw new Exception(GestionIdioma_516MF.Get_516MF("errores.contraseñaIncorrecta"));
            }
            else
            {
                user.LoginTry_516MF = 0;
                _dal.Actualizar(user);
                SessionManager_516MF.Instancia.Login_516MF(user);

                SessionManager_516MF.Instancia.Idioma_516MF = user.Idioma_516MF;

                Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Login");
                _bllEvento.GuardarEvento_516MF(evento);
            }
        }
        public void CambiarClave_516MF(string username, string contraseña)
        {
            var user = _dal.GetAll().Where(u => u.Username_516MF.Equals(username)).FirstOrDefault();
            if (user == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.usuarioNoEncontrado"));

            user.Contraseña_516MF = Encriptacion_516MF.Hashear_SHA256(contraseña);

            _dal.Actualizar(user);
            SessionManager_516MF.Instancia.Logout_516MF();
        }
        public void LogOut_516MF()
        {
            if (!SessionManager_516MF.Instancia.Logueado_516MF()) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.sesionNoIniciada"));
            SessionManager_516MF.Instancia.User.Idioma_516MF = SessionManager_516MF.Instancia.Idioma_516MF;
            Actualizar_516MF(SessionManager_516MF.Instancia.User);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Logout");
            _bllEvento.GuardarEvento_516MF(evento);
            
            SessionManager_516MF.Instancia.Logout_516MF();

        }
        #endregion

        #region "Métodos admin"
        public void Activar_516MF(Usuario_516MF user)
        {
            user.Activo_516MF = true;
            _dal.Activar(user);
            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Modificar");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        public void Desactivar_516MF(Usuario_516MF user)
        {
            user.Activo_516MF = false;
            _dal.Desactivar(user);
            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Modificar");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        public void CrearUsuario_516MF(string dni, string nombre, string apellido, string email, string rol, Perfil_516MF perfil)
        {
            Usuario_516MF user = new Usuario_516MF();
            user.DNI_516MF = dni;
            user.Nombre_516MF = nombre;
            user.Apellido_516MF = apellido;
            user.Email_516MF = email;
            user.Username_516MF = $"{dni}{apellido}";
            user.Rol_516MF = rol;
            user.ultimoIntento_516MF = new DateTime(1753, 1, 1, 0, 0, 0);
            user.Contraseña_516MF = Encriptacion_516MF.Hashear_SHA256($"{dni}{nombre}");
            user.Bloqueado_516MF = false;
            user.Activo_516MF = true;
            user.LoginTry_516MF = 0;
            user.Perfil_516MF = perfil.IdPerfil_516MF;

            _dal.Guardar(user);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Crear");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        public void DesbloquearUsuario_516MF(Usuario_516MF user)
        {
            user.Bloqueado_516MF = false;
            var c = $"{user.DNI_516MF}{user.Nombre_516MF}";
            user.Contraseña_516MF = Encriptacion_516MF.Hashear_SHA256(c);
            _dal.Actualizar(user);
            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 1, "Usuarios", "Modificar");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        #endregion

        public IList<Usuario_516MF> GetAll()
        {
            return _dal.GetAll();
        }
        public void Actualizar_516MF(Usuario_516MF user)
        {
            _dal.Actualizar(user);
        }
    }
}