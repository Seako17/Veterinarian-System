using BE_516MF;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Tls;
using Org.BouncyCastle.Utilities.Encoders;
using Servicios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DAL_516MF
{
    public class DALDV_516MF : DALAbstract_516MF
    {
        public DALDV_516MF() { }

        public string CalcularHorizontal(string tabla)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand($"SELECT * FROM {tabla}", con);
                SqlDataReader r = cmd.ExecuteReader();
                BigInteger sumaTotal = BigInteger.Zero;

                while (r.Read())
                {
                    BigInteger sumaParcial = BigInteger.Zero;
                    for (int i = 0; i < r.FieldCount; i++)
                    {
                        var valor = r.IsDBNull(i) ? "" : r.GetValue(i).ToString();
                        string hash = Encriptacion_516MF.Hashear_SHA256(valor);
                        sumaParcial += BigInteger.Parse("00" + hash, NumberStyles.HexNumber);
                    }

                    string hashParcial = Encriptacion_516MF.Hashear_SHA256(sumaParcial.ToString());
                    sumaTotal += BigInteger.Parse("00" + hashParcial, NumberStyles.HexNumber);
                }
                return sumaTotal.ToString("X");
            }
            catch(Exception) { throw; }
            finally { con.Close(); }
        }

        public string CalcularVertical(string tabla)
        {
            SqlConnection con = new SqlConnection(conn);
            List<object[]> registros = new List<object[]>();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand($"SELECT * FROM {tabla}", con);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    object[] fila = new object[r.FieldCount];
                    r.GetValues(fila);
                    registros.Add(fila);
                }

                if(registros.Count == 0) return BigInteger.Zero.ToString("X");

                BigInteger sumaTotal = BigInteger.Zero;

                int columnas = registros[0].Length;
                for (int col = 0; col < columnas; col++)
                {
                    BigInteger sumaColumna = BigInteger.Zero;

                    foreach (var fila in registros)
                    {
                        var texto = fila[col].ToString() ?? "";
                        string hash = Encriptacion_516MF.Hashear_SHA256(texto);
                        sumaColumna += BigInteger.Parse("00" + hash, NumberStyles.HexNumber);
                    }

                    string hashCol = Encriptacion_516MF.Hashear_SHA256(sumaColumna.ToString());
                    sumaTotal += BigInteger.Parse("00" + hashCol, NumberStyles.HexNumber);
                }

                return sumaTotal.ToString("X");
            }
            catch (Exception) { throw; }
            finally { con.Close(); }
        }

        public void Guardar(DigitoVerificadror_516MF dv)
        {
            SqlConnection con = new SqlConnection(conn);
            try
            {
                con.Open();
                string queryUpdate = @"UPDATE DigitoVerificador_516MF SET dvH_516MF = @horizontal,
                        dvV_516MF = @vertical WHERE nombreTabla_516MF = @nombre";
                SqlCommand cmd = new SqlCommand(queryUpdate, con);
                cmd.Parameters.AddWithValue("@horizontal", dv.dvH_516MF);
                cmd.Parameters.AddWithValue("@vertical", dv.dvV_516MF);
                cmd.Parameters.AddWithValue("@nombre", dv.nombreTabla_516MF);
                cmd.ExecuteNonQuery();
            }
            catch (Exception) { throw; }
            finally { con.Close(); }
        }

        public List<DigitoVerificadror_516MF> ObtenerTodos()
        {
            SqlConnection con = new SqlConnection(conn);
            List<DigitoVerificadror_516MF> lista = new List<DigitoVerificadror_516MF>();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM DigitoVerificador_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    DigitoVerificadror_516MF dv = new DigitoVerificadror_516MF
                    {
                        nombreTabla_516MF = r["nombreTabla_516MF"].ToString(),
                        dvH_516MF = r["dvH_516MF"].ToString(),
                        dvV_516MF = r["dvV_516MF"].ToString()
                    };
                    lista.Add(dv);
                }
                return lista;
            }
            catch (Exception) { throw; }
            finally { con.Close(); }
        }
    }
}