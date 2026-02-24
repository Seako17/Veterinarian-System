using BE_516MF;
using Microsoft.Data.SqlClient;
using Servicios;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALFactura_516MF : DALAbstract_516MF
    {
        public DALFactura_516MF() : base()
        {
            
        }

        public void GenerarFactura(Factura_516MF factura)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();

            try
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                string query = @"INSERT INTO Factura_516MF (nroAtencion_516MF, totalCobrado_516MF, fechaCobro_516MF, metodoPago_516MF)
                        VALUES (@Atencion, @Total, @Fecha, @Metodo);";

                cmd = new SqlCommand(query, con, trans);
                cmd.Parameters.AddWithValue("@Atencion", factura.Atencion_516MF);
                cmd.Parameters.AddWithValue("@Total", factura.totalCobrado_516MF);
                cmd.Parameters.AddWithValue("@Fecha", factura.fechaCobro_516MF);
                cmd.Parameters.AddWithValue("@Metodo", factura.metodoPago_516MF);

                cmd.ExecuteNonQuery();

                string queryUpdate = @"UPDATE Atencion_516MF
                SET cobrado_516MF = 1 WHERE nroAtencion_516MF = @Atencion;";

                cmd = new SqlCommand(queryUpdate, con, trans);
                cmd.Parameters.AddWithValue("@Atencion", factura.Atencion_516MF);
                cmd.ExecuteNonQuery();

                trans.Commit();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar la factura: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void GenerarFacturaCompra(FacturaCompra_516MF factura)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                string query = @"INSERT INTO FacturaCompra_516MF (nroOrden_516MF, total_516MF, fecha_516MF)
                        VALUES (@Orden, @Total, @Fecha);";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Orden", factura.nroOrden_516MF);
                cmd.Parameters.AddWithValue("@Total", factura.total_516MF);
                cmd.Parameters.AddWithValue("@Fecha", factura.fecha_516MF);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public List<FacturaCompra_516MF> TodasFactCompra()
        {
            SqlConnection con = new SqlConnection(conn);
            List<FacturaCompra_516MF> lista = new List<FacturaCompra_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM FacturaCompra_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    FacturaCompra_516MF f = new FacturaCompra_516MF
                    {
                        nroFactura_516MF = Convert.ToInt32(r["nroFactura_516MF"]),
                        nroOrden_516MF = Convert.ToInt32(r["nroOrden_516MF"]),
                        total_516MF = Convert.ToDecimal(r["total_516MF"]),
                        fecha_516MF = DateOnly.FromDateTime(Convert.ToDateTime(r["fecha_516MF"]))
                    };

                    lista.Add(f);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return lista;
        }

        public List<Factura_516MF> ObtenerFacturas()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Factura_516MF> lista = new List<Factura_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Factura_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Factura_516MF f = new Factura_516MF
                    {
                        NroFactura_516MF = Convert.ToInt32(r["nroFactura_516MF"]),
                        Atencion_516MF = Convert.ToInt32(r["nroAtencion_516MF"]),
                        totalCobrado_516MF = Convert.ToDecimal(r["totalCobrado_516MF"]),
                        fechaCobro_516MF = DateOnly.FromDateTime(Convert.ToDateTime(r["fechaCobro_516MF"])),
                        metodoPago_516MF = r["metodoPago_516MF"].ToString()
                    };

                    lista.Add(f);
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