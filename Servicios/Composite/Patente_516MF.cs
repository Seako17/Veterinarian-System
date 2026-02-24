using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF.Composite
{
    public class Patente_516MF : PermisoComponente_516MF
    {
        public Patente_516MF() : base() { }
        public Patente_516MF(int id, string nombre) : base(id, nombre) { }

        public override void AgregarHijo(PermisoComponente_516MF permiso)
        {
            throw new NotImplementedException();
        }

        public override bool ContieneNombre(string nombre)
        {
            return this.nombre == nombre;
        }

        public override bool Contiene(PermisoComponente_516MF permiso)
        {
            return (this.idPermiso_516MF == permiso.idPermiso_516MF && this.nombre == permiso.nombre);
        }

        public override void EliminarHijo(PermisoComponente_516MF permiso)
        {
            throw new NotImplementedException();
        }

        public override List<PermisoComponente_516MF> ObtenerHijos()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"{idPermiso_516MF}-{nombre}";
        }
    }
}