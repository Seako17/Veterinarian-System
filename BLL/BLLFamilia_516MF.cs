using DAL_516MF;
using Servicios_516MF;
using Servicios_516MF.Composite;
using Servicios_516MF.Observer;

namespace BLL_516MF
{
    public class BLLFamilia_516MF
    {
        DALPerfil_516MF _dal;
        BLLPerfil_516MF bllPerfil = new BLLPerfil_516MF(); BLLEvento_516MF _bllEvento;
        public BLLFamilia_516MF()
        {
            _dal = new DALPerfil_516MF(); _bllEvento = new BLLEvento_516MF();
        }

        #region FUNCIONES
        public void AgregarHijo_516MF(Familia_516MF familia, PermisoComponente_516MF hijo)
        {
            foreach (var perfil in bllPerfil.ObtenerPerfiles_516MF())
            {
                if (perfil.ObtenerPermisos().Any(x => x.nombre == familia.nombre)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.familiaAsignada"));
            }

            if (hijo is Familia_516MF f)
            {
                AsignarFamilia_516MF(familia, f);
            }
            else
            {
                AsignarPermiso_516MF(hijo, familia);
            }

            familia.AgregarHijo(hijo);
        }

        public void CrearFamilia_516MF(Familia_516MF familia)
        {
            if (string.IsNullOrWhiteSpace(familia.nombre)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
            if (ObtenerFamilias_516MF().Any(z => z.nombre == familia.nombre)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.nombreExiste"));
            if (_dal.ObtenerPermisos().Any(z => z.nombre == familia.nombre)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.nombreExiste"));
            _dal.CrearFamilia(familia);

            Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 2, "Perfiles", "Crear familia");
            _bllEvento.GuardarEvento_516MF(evento);
        }

        public List<Familia_516MF> ObtenerFamilias_516MF()
        {
            return _dal.ObtenerFamilias_516MF(); ;
        }

        public void EliminarHijoFamilia_516MF(Familia_516MF familia, PermisoComponente_516MF componente)
        {
            if (familia != null && componente != null)
            {
                if (componente is Familia_516MF)
                {
                    _dal.EliminarFamiliaFamilia(familia, componente);
                }
                else
                {
                    _dal.EliminarPermisoFamilia(familia, componente);
                }
            }
            else
            {
                throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
            }
        }

        public void EliminarFamilia_516MF(Familia_516MF familia)
        {
            if (familia != null)
            {
                _dal.EliminarFamilia_516MF(familia);
                Evento_516MF evento = Evento_516MF.GenerarEvento(_bllEvento.UltimoEvento_516MF(), 2, "Perfiles", "Eliminar familia");
                _bllEvento.GuardarEvento_516MF(evento);
            }
        }

        #endregion

        #region PRIVADO
        private bool FamiliaEsDescendiente(Familia_516MF posiblePadre, Familia_516MF posibleHija)
        {
            if (posiblePadre.idPermiso_516MF == posibleHija.idPermiso_516MF)
                return true;

            foreach (var hijo in posiblePadre.ObtenerHijos().OfType<Familia_516MF>())
            {
                if (FamiliaEsDescendiente(hijo, posibleHija))
                    return true;
            }
            return false;
        }
        private void AsignarPermiso_516MF(PermisoComponente_516MF permiso, Familia_516MF familia)
        {
            if (FamiliaContienePermiso_516MF(familia, permiso)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
            foreach (Familia_516MF comp in _dal.ObtenerFamilias_516MF())
            {
                if (FamiliaContieneFamilia_516MF(comp, familia))
                {
                    if (FamiliaContienePermiso_516MF(comp, permiso)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
                }
            }
            _dal.AgregarPermisoFamilia(familia, permiso as Patente_516MF);
        }

        private bool FamiliaContienePermiso_516MF(Familia_516MF familia, PermisoComponente_516MF permiso)
        {
            foreach (PermisoComponente_516MF comp in familia.ObtenerHijos())
            {
                if (comp is Patente_516MF p)
                {
                    if (p.idPermiso_516MF == permiso.idPermiso_516MF)
                    {
                        return true;
                    }
                }
                else if (comp is Familia_516MF f)
                {
                    if (FamiliaContienePermiso_516MF(f, permiso))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void AsignarFamilia_516MF(Familia_516MF familiaBase, Familia_516MF familiaAgregada)
        {
            if (familiaAgregada.ObtenerHijos().Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.famVacia"));
            if (familiaBase == familiaAgregada) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
            if (FamiliaContieneFamilia_516MF(familiaBase, familiaAgregada)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
            if (FamiliaContieneFamilia_516MF(familiaAgregada, familiaBase)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.circular"));


            if (HayPermisosRepetidos_516MF(familiaBase, familiaAgregada) || PermisoRepetidoEntreFamilias(familiaBase, familiaAgregada)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));

            var familiasBase = ObtenerFamiliasAnidadas_516MF(familiaBase);
            familiasBase.Add(familiaBase);

            var familiasAgregadas = ObtenerFamiliasAnidadas_516MF(familiaAgregada);
            familiasAgregadas.Add(familiaAgregada);

            if (familiasAgregadas.Any(x => familiasBase.Any(z => z.idPermiso_516MF == x.idPermiso_516MF))) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
            
            _dal.AgregarFamiliaFamilia(familiaBase, familiaAgregada);
        }

        private List<Familia_516MF> ObtenerFamiliasAnidadas_516MF(Familia_516MF familia)
        {
            List<Familia_516MF> familias = new List<Familia_516MF>();

            foreach (var hijo in familia.ObtenerHijos())
            {
                if (hijo is Familia_516MF f)
                {
                    familias.Add(f);
                    familias.AddRange(ObtenerFamiliasAnidadas_516MF(f));
                }
            }
            return familias;
        }

        private bool PermisoRepetidoEntreFamilias(Familia_516MF familiaBase, Familia_516MF familiaAgregada)
        {
            List<PermisoComponente_516MF> permisosAgregada = ObtenerPermisosFamilia_516MF(familiaAgregada);

            foreach (Familia_516MF posibleAncestro in _dal.ObtenerFamilias_516MF())
            {
                if (FamiliaContieneFamilia_516MF(posibleAncestro, familiaBase))
                {
                    List<PermisoComponente_516MF> permisosAncestro = ObtenerPermisosFamilia_516MF(posibleAncestro);
                    if (permisosAgregada.Any(p => permisosAncestro.Any(a => a.idPermiso_516MF == p.idPermiso_516MF)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool FamiliaContieneFamilia_516MF(Familia_516MF familiaBase, Familia_516MF familiaAgregada)
        {
            foreach (PermisoComponente_516MF comp in familiaBase.ObtenerHijos())
            {
                if (comp is Familia_516MF f)
                {
                    if (f.idPermiso_516MF == familiaAgregada.idPermiso_516MF) return true;
                    if (FamiliaContieneFamilia_516MF(f, familiaAgregada)) return true;
                }
            }
            return false;
        }

        private bool HayPermisosRepetidos_516MF(Familia_516MF familiaBase, Familia_516MF familiaAgregada)
        {
            List<PermisoComponente_516MF> permisosFamiliaBase = ObtenerPermisosFamilia_516MF(familiaBase);
            List<PermisoComponente_516MF> permisosFamiliaAgregada = ObtenerPermisosFamilia_516MF(familiaAgregada);
            foreach (PermisoComponente_516MF permiso in permisosFamiliaAgregada)
            {
                if (permisosFamiliaBase.Any(p => p.idPermiso_516MF == permiso.idPermiso_516MF))
                {
                    return true;
                }
            }
            return false;
        }

        private List<PermisoComponente_516MF> ObtenerPermisosFamilia_516MF(Familia_516MF familia)
        {
            List<PermisoComponente_516MF> listaPermisos = new List<PermisoComponente_516MF>();
            foreach (PermisoComponente_516MF comp in familia.ObtenerHijos())
            {
                if (comp is Patente_516MF p)
                {
                    listaPermisos.Add(p);
                }
                else if (comp is Familia_516MF f)
                {
                    listaPermisos.AddRange(ObtenerPermisosFamilia_516MF(f));
                }
            }
            return listaPermisos;
        }
        #endregion
    }
}