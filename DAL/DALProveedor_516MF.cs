using BE_516MF;
using Microsoft.Data.SqlClient;

namespace DAL_516MF
{
    public class DALProveedor_516MF : DALAbstract_516MF
    {

        public DALProveedor_516MF()
        {

        }

        public List<Proveedor_516MF> ObtenerTodos()
        {
            SqlConnection con = new SqlConnection(conn);
            List<Proveedor_516MF> lista = new();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Proveedor_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    Proveedor_516MF p = new Proveedor_516MF
                    {
                        CUIT_516MF = r["CUIT_516MF"].ToString(),
                        razonSocial_516MF = r["razonSocial_516MF"].ToString(),
                        Telefono_516MF = r["telefono_516MF"].ToString(),
                        Email_516MF = r["email_516MF"].ToString(),
                        activo_516MF = Convert.ToBoolean(r["activo_516MF"])
                    };

                    lista.Add(p);
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }

            return lista;
        }

        public void CargarProveedor(Proveedor_516MF p)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string queryInsertProveedor = @"INSERT INTO Proveedor_516MF
                                            (CUIT_516MF, razonSocial_516MF, telefono_516MF, email_516MF, activo_516MF)
                                            VALUES(@cuit, @razon, @telefono, @email, 1)";

                    SqlCommand cmdInsert = new SqlCommand(queryInsertProveedor, con, transaction);
                    cmdInsert.Parameters.AddWithValue("@cuit", p.CUIT_516MF);
                    cmdInsert.Parameters.AddWithValue("@razon", p.razonSocial_516MF);
                    cmdInsert.Parameters.AddWithValue("@telefono", p.Telefono_516MF);
                    cmdInsert.Parameters.AddWithValue("@email", p.Email_516MF);

                    cmdInsert.ExecuteNonQuery();

                    string queryInsertRelaciones = @"INSERT INTO ProdProveedor_516MF (cuit_516MF, codProducto_516MF)
                                             SELECT @cuit, codProducto_516MF FROM Producto_516MF";

                    SqlCommand cmdRelaciones = new SqlCommand(queryInsertRelaciones, con, transaction);
                    cmdRelaciones.Parameters.AddWithValue("@cuit", p.CUIT_516MF);

                    cmdRelaciones.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }

        public void EliminarProveedor(Proveedor_516MF proveedor)
        {
            SqlConnection con = new SqlConnection(conn);
            con.Open();
            SqlTransaction transaction = con.BeginTransaction();
            try
            {
                SqlCommand cmd = new SqlCommand("UPDATE Proveedor_516MF SET activo_516MF = 0 WHERE CUIT_516MF = @cuit", con, transaction);
                cmd.Parameters.AddWithValue("@cuit", proveedor.CUIT_516MF);
                cmd.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex) { transaction.Rollback(); throw new Exception(ex.Message); }
            finally
            {
                con.Close();
            }
            con.Close();
        }
    }
}
