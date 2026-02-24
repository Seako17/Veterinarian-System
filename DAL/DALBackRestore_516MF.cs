using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALBackRestore_516MF : DALAbstract_516MF
    {
        SqlConnection con;
        public DALBackRestore_516MF()
        {
            con = new SqlConnection(conn);
        }
        public void HacerBackUp_516MF(string ruta)
        {
            try
            {
                con.Open();
                string nombreArchivo = $"VitalPet.BCK_{DateTime.Now:ddMMyy_HHmm}.bak";
                string backUpArchivo = System.IO.Path.Combine(ruta, nombreArchivo);
                string comandoBackup = $"BACKUP DATABASE ProyectoIS TO DISK='{backUpArchivo}'";

                SqlCommand cmd = new SqlCommand(comandoBackup, con);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void HacerRestore_516MF(string ruta)
        {
            try
            {
                con.Open();
                using (SqlCommand setMaster = new SqlCommand("USE master;", con))
                {
                    setMaster.ExecuteNonQuery();
                }

                using (SqlCommand setSingleUser = new SqlCommand("ALTER DATABASE ProyectoIS SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", con))
                {
                    setSingleUser.ExecuteNonQuery();
                }

                string query = $"RESTORE DATABASE ProyectoIS FROM DISK = '{ruta}' WITH REPLACE;";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand setMultiUser = new SqlCommand("ALTER DATABASE ProyectoIS SET MULTI_USER;", con))
                {
                    setMultiUser.ExecuteNonQuery();
                }
            }
            finally { con.Close(); }
        }

    }
}
