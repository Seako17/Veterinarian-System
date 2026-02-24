using DAL;
using DAL_516MF;
using Servicios_516MF;
using Servicios_516MF.Composite;
using Servicios_516MF.Observer;

namespace BLL_516MF
{
    public class BLLPerfil_516MF
    {
        DALPerfil_516MF _dal; DALUsuario_516MF _dalUsuario; BLLEvento_516MF _bllEvento;

        public BLLPerfil_516MF()
        {
            _dal = new DALPerfil_516MF();
            _dalUsuario = new DALUsuario_516MF();
            _bllEvento = new BLLEvento_516MF();
        }

        #region PRIVADO
        private Perfil_516MF CargarPerfiles_516MF(Perfil_516MF perfil)
        {
            foreach (var item in _dal.ObtenerPermisosPerfil(perfil))
            {
                perfil.AgregarHijo(item);
            }
            return perfil;
        }
        private Familia_516MF CargarFamilia_516MF(Familia_516MF fam)
        {
            foreach (var item in _dal.ObtenerHijosDeFamilia(fam.idPermiso_516MF))
            {
                fam.AgregarHijo(item);
                if(item is Familia_516MF)
                {
                    CargarFamilia_516MF(item as Familia_516MF);
                }
            }
            
            return fam;
        }

        #endregion

        #region FUNCIONES
        public void AgregarHijoPerfil_516MF(Perfil_516MF perfil, PermisoComponente_516MF componente)
        {
            if (perfil == null || componente == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
            //if (Contiene(perfil, componente)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
            if (_dal.ObtenerPermisosPerfil(perfil).Any(x => x.nombre == componente.nombre)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));

            if (componente is Familia_516MF familia)
            {
                if(familia.Contiene(componente)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
                _dal.AgregarFamiliaPerfil(perfil, familia);
            }
            else
            {
                _dal.AgregarPermisoPerfil(perfil, componente);
            }
            perfil.AgregarHijo(componente);
        }
        public void CrearPerfil_516MF(Perfil_516MF perfil)
        {
            if (string.IsNullOrWhiteSpace(perfil.NombrePerfil_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
            if(ObtenerPerfiles_516MF().Any(z=> z.NombrePerfil_516MF == perfil.NombrePerfil_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.nombreExiste"));
            if (_dal.ObtenerFamilias().Any(z => z.nombre == perfil.NombrePerfil_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.nombreExiste"));
            if (_dal.ObtenerPermisos().Any(z => z.nombre == perfil.NombrePerfil_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.nombreExiste"));
            _dal.CrearPerfil(perfil);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 3, "Perfiles", "Crear perfil");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        public void EliminarPerfil_516MF(Perfil_516MF perfil)
        {
            if (_dalUsuario.GetAll().Any(x => x.Perfil_516MF == perfil.IdPerfil_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.estaAsignado"));
            _dal.EliminarPerfil(perfil);
            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 2, "Perfiles", "Eliminar perfil");
            _bllEvento.GuardarEvento_516MF(evento);
        }
        public List<Perfil_516MF> ObtenerTodos_516MF()
        {
            return _dal.ObtenerPerfiles();
        }
        public List<Perfil_516MF> ObtenerPerfiles_516MF()
        {
            var perfiles = _dal.ObtenerPerfiles();

            foreach (var perfil in perfiles)
            {
                CargarPerfiles_516MF(perfil);
            }
            return perfiles;
        }
        public void EliminarHijoPerfil_516MF(Perfil_516MF? perfil, PermisoComponente_516MF? permComponente)
        {
            if(perfil == null || permComponente == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));

            if(permComponente is Familia_516MF)
            {
                _dal.EliminarFamiliaPerfil(perfil, permComponente);
            }
            else
            {
                _dal.EliminarPermisoPerfil(perfil, permComponente);
            }
        }
        #endregion
    }
}