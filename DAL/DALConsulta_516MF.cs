using BE_516MF;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALConsulta_516MF : DALAbstract_516MF
    {

        public DALConsulta_516MF()
        {

        }

        public List<Consulta_516MF> GetAll()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Consulta_516MF> lista = new List<Consulta_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Consulta_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Consulta_516MF u = new Consulta_516MF
                    {
                        NroConsulta_516MF = Convert.ToInt16(r["NroConsulta_516MF"]),
                        Cliente_516MF = r["Cliente_516MF"].ToString(),
                        Mascota_516MF = Convert.ToInt16(r["Mascota_516MF"]),
                        Motivo_516MF = r["Motivo_516MF"].ToString(),
                        Fecha_516MF = DateOnly.FromDateTime(Convert.ToDateTime(r["Fecha_516MF"])),
                        Atendido_516MF = Convert.ToBoolean(r["Atendido_516MF"])
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las consultas: " + ex.Message);
            }

            return lista;
        }

        public void Actualizar(Consulta_516MF consulta)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                var query = @"UPDATE Consulta_516MF
                SET Atendido_516MF = @Atendido WHERE NroConsulta_516MF = @nroConsulta";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nroConsulta", consulta.NroConsulta_516MF);
                cmd.Parameters.AddWithValue("@Atendido", consulta.Atendido_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar consulta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void CargarConsulta(Consulta_516MF consulta)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                string query = @"INSERT INTO Consulta_516MF
                (Cliente_516MF, Mascota_516MF, Motivo_516MF, Fecha_516MF, Atendido_516MF)
                VALUES (@Cliente, @Mascota, @Motivo, @Fecha, @Atendido_516MF)";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Cliente", consulta.Cliente_516MF);
                cmd.Parameters.AddWithValue("@Mascota", consulta.Mascota_516MF);
                cmd.Parameters.AddWithValue("@Motivo", consulta.Motivo_516MF);
                cmd.Parameters.AddWithValue("@Fecha", consulta.Fecha_516MF);
                cmd.Parameters.AddWithValue("@Atendido_516MF", consulta.Atendido_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar consulta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}