using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF.Composite
{
    public class Perfil_516MF 
    {
        public int IdPerfil_516MF { get; set; }
        public string NombrePerfil_516MF { get; set; }

        private List<PermisoComponente_516MF> _componentes = new();

        public Perfil_516MF() { }
        public Perfil_516MF(string nombre)
        {
            NombrePerfil_516MF = nombre;
        }

        public List<PermisoComponente_516MF> ObtenerPermisos()
        {
            return _componentes;
        }

        public bool Contiene(PermisoComponente_516MF permiso)
        {
            foreach (var hijo in _componentes)
            {
                if (hijo.Contiene(permiso))
                {
                    return true;
                }
            }
            return false;
        }

        public bool ContieneNombre(string nombre)
        {
            return _componentes.Any(h => h.ContieneNombre(nombre));
        }

        public void AgregarHijo(PermisoComponente_516MF permiso)
        {
            if (Contiene(permiso)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));

            if (permiso is Familia_516MF)
            {
                foreach (var hijo in permiso.ObtenerHijos())
                {
                    if (Contiene(hijo)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
                }
            }
            _componentes.Add(permiso);
        }
    }
}