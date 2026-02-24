using BE_516MF;
using Microsoft.Data.SqlClient;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALCliente_516MF : DALAbstract_516MF
    {
        public DALCliente_516MF()
        {
        }

        public List<Cliente_516MF> GetAll()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Cliente_516MF> lista = new List<Cliente_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Cliente_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Cliente_516MF u = new Cliente_516MF
                    {
                        DNI_516MF = r["DNI_516MF"].ToString(),
                        Nombre_516MF = r["Nombre_516MF"].ToString(),
                        Apellido_516MF = r["Apellido_516MF"].ToString(),
                        Email_516MF = Encriptacion_516MF.DesencriptarAES_516MF(r["Email_516MF"].ToString()),
                        Telefono_516MF = Convert.ToInt32(r["Telefono_516MF"])
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los clientes: " + ex.Message);
            }

            return lista;
        }

        public void CargarCliente(Cliente_516MF cliente)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                string query = @"INSERT INTO Cliente_516MF
                (DNI_516MF, Nombre_516MF, Apellido_516MF, Email_516MF, Telefono_516MF)
                VALUES (@DNI, @Nombre, @Apellido, @Email, @Telefono)";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", cliente.DNI_516MF);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre_516MF);
                cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido_516MF);
                cmd.Parameters.AddWithValue("@Email", cliente.Email_516MF);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar el cliente: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
