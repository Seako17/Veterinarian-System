using BE_516MF;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALMascota_516MF : DALAbstract_516MF
    {
        public DALMascota_516MF() : base()
        {
            
        }

        public List<Mascota_516MF> GetAll()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Mascota_516MF> lista = new List<Mascota_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Mascota_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Mascota_516MF m = new Mascota_516MF
                    {
                        NroMascota_516MF = Convert.ToInt16(r["NroMascota_516MF"]),
                        Dueño_516MF = r["Dueño_516MF"].ToString(),
                        Nombre_516MF = r["Nombre_516MF"].ToString(),
                        Especie_516MF = r["Especie_516MF"].ToString(),
                        Raza_516MF = r["Raza_516MF"].ToString(),
                        Sexo_516MF = r["Sexo_516MF"].ToString()
                    };

                    lista.Add(m);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las mascotas: " + ex.Message);
            }

            return lista;
        }

        public void CargarMascota(Mascota_516MF mascota)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                string query = @"INSERT INTO Mascota_516MF
                (Dueño_516MF, Nombre_516MF, Especie_516MF, Raza_516MF, Sexo_516MF)
                VALUES (@Dueño, @Nombre, @Especie, @Raza, @Sexo)";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Dueño", mascota.Dueño_516MF);
                cmd.Parameters.AddWithValue("@Nombre", mascota.Nombre_516MF);
                cmd.Parameters.AddWithValue("@Especie", mascota.Especie_516MF);
                cmd.Parameters.AddWithValue("@Raza", mascota.Raza_516MF);
                cmd.Parameters.AddWithValue("@Sexo", mascota.Sexo_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar la mascota: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
