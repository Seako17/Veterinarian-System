using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF.Composite
{
    public class Familia_516MF : PermisoComponente_516MF
    {
        public Familia_516MF() : base() { }
        public Familia_516MF(int id, string nombre) : base(id, nombre) { }

        private List<PermisoComponente_516MF> _permisos = new List<PermisoComponente_516MF>();
        public override List<PermisoComponente_516MF> ObtenerHijos() => _permisos;
        public override void AgregarHijo(PermisoComponente_516MF permiso)
        {
            if (Contiene(permiso)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));

            if (permiso is Familia_516MF)
            {
                foreach (var hijo in permiso.ObtenerHijos())
                {
                    if (Contiene(hijo)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.permisoExiste"));
                }
            }
            _permisos.Add(permiso);
        }
        public override void EliminarHijo(PermisoComponente_516MF permiso) =>_permisos.Remove(permiso);

        public override bool Contiene(PermisoComponente_516MF permiso)
        {
            foreach (var hijo in _permisos)
            {
                if (hijo.Contiene(permiso))
                    return true;
            }
            return false;
        }

        public override bool ContieneNombre(string nombre)
        {
            if (this.nombre == nombre) return true;

            foreach (var hijo in _permisos)
            {
                if (hijo.ContieneNombre(nombre))
                    return true;
            }
            return false;
        }
    }
}