using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF.Composite
{
    public abstract class PermisoComponente_516MF
    {
        public PermisoComponente_516MF() { }
        public PermisoComponente_516MF(int id,string nombre)
        {
            idPermiso_516MF = id;
            this.nombre = nombre;
        }
        public int idPermiso_516MF { get; set; }
        public string nombre { get; set; }
        public abstract List<PermisoComponente_516MF> ObtenerHijos();
        public abstract void AgregarHijo(PermisoComponente_516MF permiso);
        public abstract void EliminarHijo(PermisoComponente_516MF permiso);

        public abstract bool Contiene(PermisoComponente_516MF permiso);

        public virtual bool ContieneNombre(string nombre)
        {
            return this.nombre == nombre;
        }

        public override string ToString()
        {
            return $"{idPermiso_516MF}-{nombre}";
        }
    }
}