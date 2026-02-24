using BE_516MF;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALCotizacion_516MF : DALAbstract_516MF
    {
        public DALCotizacion_516MF() { }

        public List<Cotizacion_516MF> ObtenerTodos()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Cotizacion_516MF> lista = new List<Cotizacion_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM SolicitudCotizacion_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Cotizacion_516MF u = new Cotizacion_516MF
                    {
                        nroSolicitud_516MF = Convert.ToInt32(r["nroSolicitud_516MF"]),
                        cuit_516MF = r["cuit_516MF"].ToString(),
                        codProducto_516MF = r["codProducto_516MF"].ToString(),
                        fecha_516MF = Convert.ToDateTime(r["fecha_516MF"])
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }

            return lista;
        }

        public void Guardar(Cotizacion_516MF c)
        {
            SqlConnection con = new SqlConnection(conn);
            List<Cotizacion_516MF> lista = new List<Cotizacion_516MF>();

            try
            {
                con.Open();
                string query = @"INSERT INTO SolicitudCotizacion_516MF (cuit_516MF, codProducto_516MF, fecha_516MF)
                                VALUES (@cuit, @producto, @fecha)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@cuit", c.cuit_516MF);
                cmd.Parameters.AddWithValue("@producto", c.codProducto_516MF);
                cmd.Parameters.AddWithValue("@fecha", c.fecha_516MF);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
    }
}