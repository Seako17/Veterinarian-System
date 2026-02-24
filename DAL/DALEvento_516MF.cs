using Microsoft.Data.SqlClient;
using Servicios_516MF;

namespace DAL_516MF
{
    public class DALEvento_516MF : DALAbstract_516MF
    {
        public DALEvento_516MF()
        {
           
        }

        public List<Evento_516MF> TraerTodos()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Evento_516MF> lista = new();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Evento_516MF", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Evento_516MF e = new Evento_516MF
                    {
                        idEvento_516MF = reader["idEvento_516MF"].ToString(),
                        user_516MF = reader["user_516MF"].ToString(),
                        fecha_516MF = Convert.ToDateTime(reader["fecha_516MF"].ToString()),
                        criticidad_516MF = Convert.ToInt16(reader["criticidad_516MF"]),
                        modulo_516MF = reader["modulo_516MF"].ToString(),
                        evento_516MF = reader["evento_516MF"].ToString(),
                    };

                    lista.Add(e);
                }
                return lista;
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            finally
            {
                con.Close();
            }
        }
        public void Guardar(Evento_516MF evento)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                string consulta = @"INSERT INTO Evento_516MF 
                                (idEvento_516MF, user_516MF, fecha_516MF, criticidad_516MF, modulo_516MF, evento_516MF)
                                VALUES (@IdEvento, @User, @Fecha, @Criticidad, @Modulo, @Evento)";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdEvento", evento.idEvento_516MF);
                cmd.Parameters.AddWithValue("@User", evento.user_516MF);
                cmd.Parameters.AddWithValue("@Fecha", evento.fecha_516MF);
                cmd.Parameters.AddWithValue("@Criticidad", evento.criticidad_516MF);
                cmd.Parameters.AddWithValue("@Modulo", evento.modulo_516MF);
                cmd.Parameters.AddWithValue("@Evento", evento.evento_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            finally { con.Close(); }
        }
        public Evento_516MF TraerUltimo()
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                string consulta = @"SELECT TOP 1 * 
                            FROM Evento_516MF
                            ORDER BY idEvento_516MF DESC";

                SqlCommand cmd = new SqlCommand(consulta, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    return new Evento_516MF
                    {
                        idEvento_516MF = reader["idEvento_516MF"].ToString(),
                        user_516MF = reader["user_516MF"].ToString(),
                        fecha_516MF = Convert.ToDateTime(reader["fecha_516MF"]),
                        criticidad_516MF = Convert.ToInt16(reader["criticidad_516MF"]),
                        modulo_516MF = reader["modulo_516MF"].ToString(),
                        evento_516MF = reader["evento_516MF"].ToString(),
                    };
                }
            }
            return null;
        }
    }
}