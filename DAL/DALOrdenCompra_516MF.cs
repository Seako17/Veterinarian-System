using BE_516MF;
using Microsoft.Data.SqlClient;

namespace DAL_516MF
{
    public class DALOrdenCompra_516MF : DALAbstract_516MF
    {
        public DALOrdenCompra_516MF() : base() { }

        public void Actualizar(OrdenCompra_516MF pedido)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Update OrdenCompra_516MF Set recibido_516MF = 1 where idOrden_516MF = @id", con);
                cmd.Parameters.AddWithValue("@id", pedido.id_516MF);
                cmd.ExecuteNonQuery();
            }
            catch { throw; }
        }
        public void Guardar(string proveedor, List<ProductoOrden_516MF> productos)
        {
            SqlConnection con = new SqlConnection(conn);
            con.Open();
            SqlTransaction tran = con.BeginTransaction();

            try
            {
                string sqlOrden = @"INSERT INTO OrdenCompra_516MF (proveedor_516MF, fechaOrden_516MF, recibido_516MF)
                                    VALUES (@prov, GETDATE(), 0);
                                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmdOrden = new SqlCommand(sqlOrden, con, tran);
                cmdOrden.Parameters.AddWithValue("@prov", proveedor);
                int idOrden = Convert.ToInt32(cmdOrden.ExecuteScalar());

                foreach (var item in productos)
                {
                    string sqlDet = @"INSERT INTO ProductoOrden_516MF (idOrden_516MF, codProducto_516MF, cantidad_516MF, precioAcordado_516MF)
                                      VALUES (@idOrden, @cod, @cant, @precio);";

                    SqlCommand cmdDet = new SqlCommand(sqlDet, con, tran);
                    cmdDet.Parameters.AddWithValue("@idOrden", idOrden);
                    cmdDet.Parameters.AddWithValue("@cod", item.codProducto_516MF);
                    cmdDet.Parameters.AddWithValue("@cant", item.cantidad_516MF);
                    cmdDet.Parameters.AddWithValue("@precio", item.precio_516MF);
                    cmdDet.ExecuteNonQuery();
                }
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        public List<OrdenCompra_516MF> Todos()
        {
            List<OrdenCompra_516MF> lista = new();
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM OrdenCompra_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();
                while(r.Read())
                {
                    OrdenCompra_516MF o = new OrdenCompra_516MF
                    {
                        id_516MF = Convert.ToInt32(r["idOrden_516MF"]),
                        proveedor_516MF = r["proveedor_516MF"].ToString(),
                        fecha_516MF = Convert.ToDateTime(r["fechaOrden_516MF"].ToString()),
                        recibido_516MF = Convert.ToBoolean(r["recibido_516MF"]),
                        pagado_516MF = Convert.ToBoolean(r["pagado_516MF"])
                    };
                    lista.Add(o);
                }
            }
            catch { throw; }

            return lista;
        }
        public List<ProductoOrden_516MF> ObtenerProductosDeOrden(int idOrden)
        {
            List<ProductoOrden_516MF> productos = new List<ProductoOrden_516MF>();
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                string query = @"SELECT codProducto_516MF, cantidad_516MF, precioAcordado_516MF FROM ProductoOrden_516MF WHERE idOrden_516MF = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idOrden);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    productos.Add(new ProductoOrden_516MF
                    {
                        codProducto_516MF = r["codProducto_516MF"].ToString(),
                        cantidad_516MF = Convert.ToInt32(r["cantidad_516MF"]),
                        precio_516MF = Convert.ToDecimal(r["precioAcordado_516MF"])
                    });
                }
            }
            catch { throw; }

            return productos;
        }

        public void Pagar(OrdenCompra_516MF orden)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Update OrdenCompra_516MF Set pagado_516MF = 1 where idOrden_516MF = @id", con);
                cmd.Parameters.AddWithValue("@id", orden.id_516MF);
                cmd.ExecuteNonQuery();
            }
            catch { throw; }
        }
    }
}