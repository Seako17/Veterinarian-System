using System.Data.Common;
using DAL_516MF;
using Microsoft.Data.SqlClient;
using Servicios;

namespace DAL
{
    public class DALUsuario_516MF : DALAbstract_516MF
    {
        public DALUsuario_516MF() : base()
        {
            
        }

        public void Guardar(Usuario_516MF user)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                string query = @"INSERT INTO Usuario_516MF
                (DNI_516MF, Nombre_516MF, Apellido_516MF, Email_516MF, Contraseña_516MF, Rol_516MF, Bloqueado_516MF, Activo_516MF, LoginTry_516MF, ultimoIntento_516MF, Username_516MF, Perfil_516MF)
                VALUES (@DNI, @Nombre, @Apellido, @Email, @Contraseña, @Rol, @Bloqueado, @Activo, @LoginTry, @lastTry, @Username, @perfil)";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", user.DNI_516MF);
                cmd.Parameters.AddWithValue("@Nombre", user.Nombre_516MF);
                cmd.Parameters.AddWithValue("@Apellido", user.Apellido_516MF);
                cmd.Parameters.AddWithValue("@Email", user.Email_516MF);
                cmd.Parameters.AddWithValue("@Contraseña", user.Contraseña_516MF);
                cmd.Parameters.AddWithValue("@Rol", user.Rol_516MF);
                cmd.Parameters.AddWithValue("@Bloqueado", user.Bloqueado_516MF);
                cmd.Parameters.AddWithValue("@Activo", user.Activo_516MF);
                cmd.Parameters.AddWithValue("@LoginTry", user.LoginTry_516MF);
                cmd.Parameters.AddWithValue("@lastTry", user.ultimoIntento_516MF);
                cmd.Parameters.AddWithValue("@Username", user.Username_516MF);
                cmd.Parameters.AddWithValue("@perfil", user.Perfil_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar el usuario: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        public void Actualizar(Usuario_516MF user)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd;

            try
            {
                con.Open();
                string query = @"UPDATE Usuario_516MF
                         SET Contraseña_516MF = @Contraseña, LoginTry_516MF = @LoginTry, Nombre_516MF = @Nombre, Apellido_516MF = @Apellido, Rol_516MF = @Rol, 
                            ultimoIntento_516MF = @lastTry, Bloqueado_516MF = @Bloqueado, Username_516MF = @Username, Email_516MF = @Email, Idioma_516MF = @Idioma,
                            Perfil_516MF = @perfil WHERE DNI_516MF = @Dni";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Dni", user.DNI_516MF);
                cmd.Parameters.AddWithValue("@Email", user.Email_516MF);
                cmd.Parameters.AddWithValue("@Nombre", user.Nombre_516MF);
                cmd.Parameters.AddWithValue("@Apellido", user.Apellido_516MF);
                cmd.Parameters.AddWithValue("@LoginTry", user.LoginTry_516MF);
                cmd.Parameters.AddWithValue("@Rol", user.Rol_516MF);
                cmd.Parameters.AddWithValue("@Contraseña", user.Contraseña_516MF);
                cmd.Parameters.AddWithValue("@lastTry", user.ultimoIntento_516MF);
                cmd.Parameters.AddWithValue("@Bloqueado", user.Bloqueado_516MF);
                cmd.Parameters.AddWithValue("@Username", user.Username_516MF);
                cmd.Parameters.AddWithValue("@Idioma", user.Idioma_516MF);
                cmd.Parameters.AddWithValue("@perfil", user.Perfil_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw new Exception("Error al actualizar usuario", e);
            }
            finally
            {
                con.Close();
            }
        }
        public void Bloquear(Usuario_516MF user)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd;

            try
            {
                con.Open();
                string query = @"UPDATE Usuario_516MF
                         SET Bloqueado_516MF = @Bloqueado, LoginTry_516MF = @LoginTry
                         WHERE DNI_516MF = @DNI";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Bloqueado", user.Bloqueado_516MF);
                cmd.Parameters.AddWithValue("@DNI", user.DNI_516MF);
                cmd.Parameters.AddWithValue("@LoginTry", user.LoginTry_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw new Exception("Error al bloquear el usuario", e);
            }
            finally
            {
                con.Close();
            }
        }
        public void Desactivar(Usuario_516MF user)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd;

            try
            {
                con.Open();
                string query = @"UPDATE Usuario_516MF
                         SET Activo_516MF = @Activo
                         WHERE DNI_516MF = @DNI";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", user.DNI_516MF);
                cmd.Parameters.AddWithValue("@Activo", user.Activo_516MF);

                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                throw new Exception("Error al desactivar usuario", e);
            }
            finally
            {
                con.Close();
            }
        }
        public void Activar(Usuario_516MF user)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd;

            try
            {
                con.Open();
                string query = @"UPDATE Usuario_516MF
                         SET Activo_516MF = @Activo
                         WHERE DNI_516MF = @DNI";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", user.DNI_516MF);
                cmd.Parameters.AddWithValue("@Activo", user.Activo_516MF);

                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                throw new Exception("Error al activar usuario", e);
            }
            finally
            {
                con.Close();
            }
        }
        public IList<Usuario_516MF> GetAll()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Usuario_516MF> lista = new List<Usuario_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Usuario_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Usuario_516MF u = new Usuario_516MF
                    {
                        DNI_516MF = r["DNI_516MF"].ToString(),
                        Nombre_516MF = r["Nombre_516MF"].ToString(),
                        Apellido_516MF = r["Apellido_516MF"].ToString(),
                        Email_516MF = r["Email_516MF"].ToString(),
                        Contraseña_516MF = r["Contraseña_516MF"].ToString(),
                        Rol_516MF = r["Rol_516MF"].ToString(),
                        ultimoIntento_516MF = (DateTime)r["ultimoIntento_516MF"],
                        Bloqueado_516MF = Convert.ToBoolean(r["Bloqueado_516MF"]),
                        Activo_516MF = Convert.ToBoolean(r["Activo_516MF"]),
                        LoginTry_516MF = Convert.ToInt32(r["LoginTry_516MF"]),
                        Username_516MF = r["Username_516MF"].ToString(),
                        Idioma_516MF = r["Idioma_516MF"].ToString(),
                        Perfil_516MF = Convert.ToInt16(r["Perfil_516MF"])
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los usuarios: " + ex.Message);
            }

            return lista;
        }
    }
}