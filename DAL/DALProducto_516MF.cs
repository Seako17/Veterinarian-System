using BE_516MF;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALProducto_516MF : DALAbstract_516MF
    {
        public DALProducto_516MF() : base()
        {
            
        }

        public List<Producto_516MF> GetAll()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Producto_516MF> lista = new List<Producto_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Producto_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Producto_516MF u = new Producto_516MF
                    {
                        codProducto_516MF = r["codProducto_516MF"].ToString(),
                        nombreProducto_516MF = r["nombreProducto_516MF"].ToString(),
                        precioProducto_516MF = Convert.ToDecimal(r["precioProducto_516MF"]),
                        cantidadProducto_516MF = Convert.ToInt32(r["cantidadProducto_516MF"]),
                        tipoProducto_516MF = r["tipoProducto_516MF"].ToString(),
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los productos: " + ex.Message);
            }

            return lista;
        }
        public void CargarProducto(Producto_516MF producto)
        {
            SqlConnection con = new SqlConnection(conn);
            SqlCommand cmd = new SqlCommand();
            con.Open();
            SqlTransaction tran = con.BeginTransaction();
            try
            {
                string query = @"INSERT INTO Producto_516MF
                (codProducto_516MF, nombreProducto_516MF, precioProducto_516MF, cantidadProducto_516MF, tipoProducto_516MF)
                VALUES (@Codigo, @Nombre, @Precio, @Cantidad, @tipo)";

                cmd = new SqlCommand(query, con, tran);
                cmd.Parameters.AddWithValue("@Codigo", producto.codProducto_516MF);
                cmd.Parameters.AddWithValue("@Nombre", producto.nombreProducto_516MF);
                cmd.Parameters.AddWithValue("@Precio", producto.precioProducto_516MF);
                cmd.Parameters.AddWithValue("@Cantidad", producto.cantidadProducto_516MF);
                cmd.Parameters.AddWithValue("@tipo", producto.tipoProducto_516MF);

                cmd.ExecuteNonQuery();

                string queryRelaciones = @"
                INSERT INTO ProdProveedor_516MF (cuit_516MF, codProducto_516MF)
                SELECT CUIT_516MF, @Codigo FROM Proveedor_516MF;";

                SqlCommand cmdRelaciones = new SqlCommand(queryRelaciones, con, tran);
                cmdRelaciones.Parameters.AddWithValue("@Codigo", producto.codProducto_516MF);
                cmdRelaciones.ExecuteNonQuery();

                tran.Commit();
            }
            catch (Exception ex)
            {
                tran.Rollback(); throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
            con.Close();
        }
        public List<ProductoC_516MF> ProductosC()
        {
            var lista = new List<ProductoC_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT * FROM Producto_C_516MF", con);

                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    lista.Add(new ProductoC_516MF
                    {
                        id_516MF = Convert.ToInt16(r["id"]),
                        codProducto_516MF = r["codProducto_516MF"].ToString(),
                        nombreProducto_516MF = r["nombreProducto_516MF"].ToString(),
                        precioProducto_516MF = Convert.ToDecimal(r["precioProducto_516MF"]),
                        cantidadProducto_516MF = Convert.ToInt32(r["cantidadProducto_516MF"]),
                        tipoProducto_516MF = r["tipoProducto_516MF"].ToString(),
                        fechaCambio_516MF = Convert.ToDateTime(r["fechaCambio_516MF"]),
                        activo_516MF = Convert.ToBoolean(r["activo_516MF"]),
                    });
                }
                con.Close();
            }

            return lista;
        }
        public void ActualizarStock(string codProducto, int cantidadSumar)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                UPDATE Producto_516MF
                SET cantidadProducto_516MF = cantidadProducto_516MF + @Cantidad
                WHERE codProducto_516MF = @Codigo;", con);

                cmd.Parameters.AddWithValue("@Cantidad", cantidadSumar);
                cmd.Parameters.AddWithValue("@Codigo", codProducto);

                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void ActualizarPrecio(string codProducto, decimal nuevoPrecio)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                UPDATE Producto_516MF
                SET precioProducto_516MF = @Precio
                WHERE codProducto_516MF = @Codigo;", con);

                cmd.Parameters.AddWithValue("@Precio", nuevoPrecio);
                cmd.Parameters.AddWithValue("@Codigo", codProducto);

                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void ActivarProductoC(string id, string cod)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    SqlCommand cmdDesactivar = new SqlCommand(@"UPDATE Producto_C_516MF SET activo_516MF = 0 WHERE codProducto_516MF = @Codigo", con, tran);
                    cmdDesactivar.Parameters.AddWithValue("@Codigo", cod);
                    cmdDesactivar.ExecuteNonQuery();

                    SqlCommand cmdActivar = new SqlCommand(@"UPDATE Producto_C_516MF SET activo_516MF = 1 WHERE id = @IdVersion", con, tran);
                    cmdActivar.Parameters.AddWithValue("@IdVersion", id);
                    cmdActivar.ExecuteNonQuery();

                    SqlCommand cmdActualizarPrincipal = new SqlCommand(@"UPDATE P
                    SET 
                        P.nombreProducto_516MF = C.nombreProducto_516MF,
                        P.precioProducto_516MF = C.precioProducto_516MF,
                        P.cantidadProducto_516MF = C.cantidadProducto_516MF,
                        P.tipoProducto_516MF = C.tipoProducto_516MF
                    FROM Producto_516MF P
                    JOIN Producto_C_516MF C ON P.codProducto_516MF = C.codProducto_516MF
                    WHERE C.id = @IdVersion", con, tran);

                    cmdActualizarPrincipal.Parameters.AddWithValue("@IdVersion", id);
                    cmdActualizarPrincipal.ExecuteNonQuery();

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public List<Proveedor_516MF> prodProveedor(Producto_516MF p)
        {
            List<Proveedor_516MF> lista = new List<Proveedor_516MF>();
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                string query = @"SELECT pr.CUIT_516MF, pr.razonSocial_516MF, pr.telefono_516MF, pr.email_516MF
                                FROM ProdProveedor_516MF pp INNER JOIN Proveedor_516MF pr ON pp.cuit_516MF = pr.cuit_516MF
                                WHERE pp.codProducto_516MF = @codProducto AND pr.activo_516MF = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@codProducto", p.codProducto_516MF);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Proveedor_516MF prov = new Proveedor_516MF
                    {
                        CUIT_516MF = dr["CUIT_516MF"].ToString(),
                        razonSocial_516MF = dr["razonSocial_516MF"].ToString(),
                        Telefono_516MF = dr["telefono_516MF"].ToString(),
                        Email_516MF = dr["email_516MF"].ToString()
                    };
                    lista.Add(prov);
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }

            return lista;
        }
    }
}
