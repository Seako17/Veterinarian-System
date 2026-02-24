using BE_516MF;
using Microsoft.Data.SqlClient;

namespace DAL_516MF
{
    public class DALAtencion_516MF : DALAbstract_516MF
    {

        public DALAtencion_516MF()
        {

        }

        public List<Atencion_516MF> GetAll()
        {

            SqlConnection con = new SqlConnection(conn);
            List<Atencion_516MF> lista = new List<Atencion_516MF>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Atencion_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Atencion_516MF u = new Atencion_516MF
                    {
                        NroAtencion_516MF = Convert.ToInt32(r["nroAtencion_516MF"]),
                        NroConsulta_516MF = Convert.ToInt16(r["nroConsulta_516MF"]),
                        Diagnostico_516MF = r["diagnostico_516MF"].ToString(),
                        Observaciones_516MF = r["observaciones_516MF"].ToString(),
                        Cobrado_516MF = Convert.ToBoolean(r["cobrado_516MF"])
                    };

                    lista.Add(u);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las atenciones: " + ex.Message);
            }

            return lista;
        }
        public void CargarAtencion(Atencion_516MF atencion, List<ProductoAtencion_516MF> productos)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {

                    SqlCommand cmdAtencion = new SqlCommand(@"
                        INSERT INTO Atencion_516MF (nroConsulta_516MF, diagnostico_516MF, observaciones_516MF, cobrado_516MF)
                        VALUES (@consulta, @diag, @obs, @cobrado);
                        SELECT SCOPE_IDENTITY();", con, trans);

                    cmdAtencion.Parameters.AddWithValue("@consulta", atencion.NroConsulta_516MF);
                    cmdAtencion.Parameters.AddWithValue("@diag", atencion.Diagnostico_516MF);
                    cmdAtencion.Parameters.AddWithValue("@obs", atencion.Observaciones_516MF);
                    cmdAtencion.Parameters.AddWithValue("@cobrado", atencion.Cobrado_516MF);

                    int nroAtencion = Convert.ToInt32(cmdAtencion.ExecuteScalar());

                    foreach (var prod in productos)
                    {
                        SqlCommand cmdProd = new SqlCommand(@"
                            INSERT INTO ProductoAtencion_516MF (nroAtencion_516MF, codProducto_516MF, cantidad_516MF)
                            VALUES (@nro, @cod, @cant);", con, trans);

                        cmdProd.Parameters.AddWithValue("@nro", nroAtencion);
                        cmdProd.Parameters.AddWithValue("@cod", prod.codProducto_516MF);
                        cmdProd.Parameters.AddWithValue("@cant", prod.cantidad_516MF);
                        cmdProd.ExecuteNonQuery();

                        SqlCommand cmdStock = new SqlCommand(@"
                            UPDATE Producto_516MF
                            SET cantidadProducto_516MF = cantidadProducto_516MF - @cant
                            WHERE codProducto_516MF = @cod", con, trans);

                        cmdStock.Parameters.AddWithValue("@cant", prod.cantidad_516MF);
                        cmdStock.Parameters.AddWithValue("@cod", prod.codProducto_516MF);
                        cmdStock.ExecuteNonQuery();
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception("Error al guardar la atención completa: " + ex.Message);
                }
            }
        }
        public List<ProductoAtencion_516MF> ObtenerProductosAtencion(Atencion_516MF atencion)
        {
            List<ProductoAtencion_516MF> productos = new List<ProductoAtencion_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                SELECT  ap.codProducto_516MF, ap.cantidad_516MF
                FROM ProductoAtencion_516MF ap
                WHERE ap.nroAtencion_516MF = @nro", con);

                cmd.Parameters.AddWithValue("@nro", atencion.NroAtencion_516MF);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    productos.Add(new ProductoAtencion_516MF
                    {
                        NroAtencion_516MF = atencion.NroAtencion_516MF,
                        codProducto_516MF = reader["codProducto_516MF"].ToString(),
                        cantidad_516MF = Convert.ToInt32(reader["cantidad_516MF"])
                    });
                }
            }
            return productos;
        }
        public void AgregarProductoAtencion(ProductoAtencion_516MF producto)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                try
                {

                    SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO ProductoAtencion_516MF (nroAtencion_516MF, codProducto_516MF, cantidad_516MF)
                            VALUES (@nro, @cod, @cant);", con, trans);

                    cmd.Parameters.AddWithValue("@nro", producto.NroAtencion_516MF);
                    cmd.Parameters.AddWithValue("@cod", producto.codProducto_516MF);
                    cmd.Parameters.AddWithValue("@cant", producto.cantidad_516MF);
                    cmd.ExecuteNonQuery();

                    SqlCommand cmdStock = new SqlCommand(@"
                            UPDATE Producto_516MF
                            SET cantidadProducto_516MF = cantidadProducto_516MF - @cant
                            WHERE codProducto_516MF = @cod", con, trans);

                    cmdStock.Parameters.AddWithValue("@cant", producto.cantidad_516MF);
                    cmdStock.Parameters.AddWithValue("@cod", producto.codProducto_516MF);
                    cmdStock.ExecuteNonQuery();

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }
        public void ActualizarProductoAtencion(ProductoAtencion_516MF p)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    string query = @" UPDATE ProductoAtencion_516MF
                    SET cantidad_516MF = cantidad_516MF + @cant
                    WHERE nroAtencion_516MF = @nro AND codProducto_516MF = @cod;";

                    SqlCommand cmd = new SqlCommand(query, con, trans);
                    cmd.Parameters.AddWithValue("@cant", p.cantidad_516MF);
                    cmd.Parameters.AddWithValue("@nro", p.NroAtencion_516MF);
                    cmd.Parameters.AddWithValue("@cod", p.codProducto_516MF);

                    cmd.ExecuteNonQuery();

                    SqlCommand cmdStock = new SqlCommand(@"
                            UPDATE Producto_516MF
                            SET cantidadProducto_516MF = cantidadProducto_516MF - @cant
                            WHERE codProducto_516MF = @cod", con, trans);

                    cmdStock.Parameters.AddWithValue("@cant", p.cantidad_516MF);
                    cmdStock.Parameters.AddWithValue("@cod", p.codProducto_516MF);

                    cmdStock.ExecuteNonQuery();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public void EliminarProdAtencion(ProductoAtencion_516MF p)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    string querySelect = @"SELECT cantidad_516MF FROM ProductoAtencion_516MF 
                                        WHERE nroAtencion_516MF = @nro AND codProducto_516MF = @cod";

                    SqlCommand cmdSelect = new SqlCommand(querySelect, con, trans);
                    cmdSelect.Parameters.AddWithValue("@nro", p.NroAtencion_516MF);
                    cmdSelect.Parameters.AddWithValue("@cod", p.codProducto_516MF);

                    object result = cmdSelect.ExecuteScalar();
                    if (result == null) throw new Exception();

                    int cantidad = Convert.ToInt32(result);

                    string queryUpdateStock = @"UPDATE Producto_516MF SET cantidadProducto_516MF = cantidadProducto_516MF + @cant WHERE codProducto_516MF = @cod";

                    SqlCommand cmdUpdateStock = new SqlCommand(queryUpdateStock, con, trans);
                    cmdUpdateStock.Parameters.AddWithValue("@cant", cantidad);
                    cmdUpdateStock.Parameters.AddWithValue("@cod", p.codProducto_516MF);
                    cmdUpdateStock.ExecuteNonQuery();

                    string queryDelete = @"DELETE FROM ProductoAtencion_516MF
                                   WHERE nroAtencion_516MF = @nro AND codProducto_516MF = @cod";

                    SqlCommand cmdDelete = new SqlCommand(queryDelete, con, trans);
                    cmdDelete.Parameters.AddWithValue("@nro", p.NroAtencion_516MF);
                    cmdDelete.Parameters.AddWithValue("@cod", p.codProducto_516MF);
                    cmdDelete.ExecuteNonQuery();

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}