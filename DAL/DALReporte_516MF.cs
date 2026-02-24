using BE_516MF;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALReporte_516MF : DALAbstract_516MF
    {
        public DALReporte_516MF() : base()
        {
            
        }
        public List<CompraReporte> ObtenerCompras(DateTime desde, DateTime hasta)
        {
            List<CompraReporte> lista = new();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                string query = @"SELECT oc.idOrden_516MF, oc.fechaOrden_516MF, pr.razonSocial_516MF, oc.recibido_516MF, oc.pagado_516MF,
                                po.codProducto_516MF, po.cantidad_516MF, po.precioAcordado_516MF,
                                p.nombreProducto_516MF, p.tipoProducto_516MF
                                FROM OrdenCompra_516MF oc
                                INNER JOIN ProductoOrden_516MF po ON oc.idOrden_516MF = po.idOrden_516MF
                                INNER JOIN Producto_516MF p ON p.codProducto_516MF = po.codProducto_516MF
                                INNER JOIN Proveedor_516MF pr ON pr.CUIT_516MF = oc.proveedor_516MF
                                WHERE oc.fechaOrden_516MF BETWEEN @d AND @h";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@d", desde);
                cmd.Parameters.AddWithValue("@h", hasta);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new CompraReporte
                        {
                            IdOrden = dr.GetInt32(0),
                            Fecha = dr.GetDateTime(1),
                            Proveedor = dr.GetString(2),
                            Recibido = dr.GetBoolean(3),
                            Pagado = dr.GetBoolean(4),
                            CodProducto = dr.GetString(5),
                            Cantidad = dr.GetInt32(6),
                            PrecioAcordado = dr.GetDecimal(7),
                            NombreProducto = dr.GetString(8),
                            TipoProducto = dr.GetString(9)
                        });
                    }
                }
            }

            return lista;
        }
    }
}
