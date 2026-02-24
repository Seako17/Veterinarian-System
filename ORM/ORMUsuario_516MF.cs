using System.Data;
using BE;
using DAL;
using Servicios;

namespace ORM
{
    public class ORMUsuario_516MF
    {
        DALUsuario_516MF dal; DataSet ds;
        public ORMUsuario_516MF()
        {
            dal = new DALUsuario_516MF(); ds = dal.RetornaDS(); 
        }

        public void Alta(Usuario_516MF value)
        {
            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow().ItemArray = [value.Email_0516MF, value.Contraseña_0516MF, value.Rol_0516MF]);
        }

        public IList<Usuario_516MF> GetAll()
        {
            List<Usuario_516MF> aux = new List<Usuario_516MF>();
            foreach(DataRow dr in ds.Tables[0].Rows)
            {
                if(dr.RowState != DataRowState.Deleted)
                {
                    aux.Add(new Usuario_516MF(dr.ItemArray));
                }
            }
            return aux;
        }

        public void Guardar() { dal.Guardar(); }
    }
}