using Microsoft.Data.SqlClient;
using Servicios_516MF.Composite;

namespace DAL_516MF
{
    public class DALPerfil_516MF : DALAbstract_516MF
    {
        public DALPerfil_516MF() : base()
        {
            
        }

        #region RETORNAN LISTAS
        public List<Patente_516MF> ObtenerPermisos()
        {
            List<Patente_516MF> patentes = new List<Patente_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"SELECT * FROM Permiso_516MF", con);

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        patentes.Add(new Patente_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idPermiso_516MF"]),
                            nombre = r["nombrePermiso_516MF"].ToString()
                        });
                    }
                }
            }

            return patentes;
        }
        public List<PermisoComponente_516MF> ObtenerPermisosPerfil(Perfil_516MF p)
        {
            List<PermisoComponente_516MF> permisos = new List<PermisoComponente_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmdPatentes = new SqlCommand(@"SELECT p.idPermiso_516MF, p.nombrePermiso_516MF FROM Permiso_516MF p
                INNER JOIN PermisoPerfil_516MF pp ON p.idPermiso_516MF = pp.idPermiso_516MF WHERE pp.idPerfil_516MF = @idPerfil", con);
                cmdPatentes.Parameters.AddWithValue("@idPerfil", p.IdPerfil_516MF);

                using (SqlDataReader r = cmdPatentes.ExecuteReader())
                {
                    while (r.Read())
                    {
                        permisos.Add(new Patente_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idPermiso_516MF"]),
                            nombre = r["nombrePermiso_516MF"].ToString()
                        });
                    }
                }

                SqlCommand cmdFamilias = new SqlCommand(@"SELECT f.idFamilia_516MF, f.nombreFamilia_516MF FROM Familia_516MF f
                INNER JOIN FamiliaPerfil_516MF fp ON f.idFamilia_516MF = fp.idFamilia_516MF WHERE fp.idPerfil_516MF = @idPerfil", con);
                cmdFamilias.Parameters.AddWithValue("@idPerfil", p.IdPerfil_516MF);

                using (SqlDataReader r = cmdFamilias.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Familia_516MF familia = new Familia_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idFamilia_516MF"]),
                            nombre = r["nombreFamilia_516MF"].ToString()
                        };

                        var hijos = ObtenerHijosDeFamilia(familia.idPermiso_516MF);
                        foreach (var hijo in hijos)
                        {
                            familia.AgregarHijo(hijo);
                        }

                        permisos.Add(familia);
                    }
                }
            }
            return permisos;
        }
        public List<PermisoComponente_516MF> ObtenerHijosDeFamilia(int idFamilia)
        {
            List<PermisoComponente_516MF> permisos = new List<PermisoComponente_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmdPermisos = new SqlCommand(@"SELECT p.idPermiso_516MF, p.nombrePermiso_516MF FROM Permiso_516MF p
                INNER JOIN FamiliaPermiso_516MF fp ON p.idPermiso_516MF = fp.idPermiso_516MF WHERE fp.idFamilia_516MF = @idFamilia", con);
                cmdPermisos.Parameters.AddWithValue("@idFamilia", idFamilia);

                using (SqlDataReader r = cmdPermisos.ExecuteReader())
                {
                    while (r.Read())
                    {
                        permisos.Add(new Patente_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idPermiso_516MF"]),
                            nombre = r["nombrePermiso_516MF"].ToString()
                        });
                    }
                }

                SqlCommand cmdSubfamilias = new SqlCommand(@"SELECT f.idFamilia_516MF, f.nombreFamilia_516MF FROM Familia_516MF f
                INNER JOIN FamiliaFamilia_516MF ff ON f.idFamilia_516MF = ff.idFamiliaRelacionado_516MF WHERE ff.idFamilia_516MF = @idFamilia", con);
                cmdSubfamilias.Parameters.AddWithValue("@idFamilia", idFamilia);

                using (SqlDataReader r = cmdSubfamilias.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Familia_516MF subfamilia = new Familia_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idFamilia_516MF"]),
                            nombre = r["nombreFamilia_516MF"].ToString()
                        };

                        var hijos = ObtenerHijosDeFamilia(subfamilia.idPermiso_516MF);

                        foreach (var hijo in hijos)
                        {
                            subfamilia.ObtenerHijos().Add(hijo); 
                        }
                        permisos.Add(subfamilia);
                    }
                }
            }

            return permisos;
        }

        #endregion

        #region CREACION
        public void CrearFamilia(Familia_516MF familia)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO Familia_516MF (nombreFamilia_516MF) VALUES (@nombre)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", familia.nombre);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CrearPerfil(Perfil_516MF perfil)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO Perfil_516MF (nombrePerfil_516MF) VALUES (@nombre)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", perfil.NombrePerfil_516MF);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region FAMILIAS
        public void AgregarFamiliaFamilia(Familia_516MF familia, Familia_516MF fRelacionado)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO FamiliaFamilia_516MF (idFamilia_516MF, idFamiliaRelacionado_516MF)
                         VALUES (@idPadre, @idHija)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idPadre", familia.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idHija", fRelacionado.idPermiso_516MF);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void AgregarPermisoFamilia(Familia_516MF familia, Patente_516MF hijo)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO FamiliaPermiso_516MF (idFamilia_516MF, idPermiso_516MF)
                         VALUES (@idFamilia, @idPermiso)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idFamilia", familia.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idPermiso", hijo.idPermiso_516MF);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarFamilia_516MF(Familia_516MF familia)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@idFamilia", familia.idPermiso_516MF);

                    cmd.CommandText = @"DELETE FROM FamiliaPermiso_516MF WHERE idFamilia_516MF = @idFamilia";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"DELETE FROM FamiliaFamilia_516MF WHERE idFamilia_516MF = @idFamilia OR idFamiliaRelacionado_516MF = @idFamilia";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"DELETE FROM Familia_516MF WHERE idFamilia_516MF = @idFamilia";
                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Error al eliminar la familia y sus relaciones: " + ex.Message, ex);
                }
            }
        }
        public List<Familia_516MF> ObtenerFamilias()
        {
            List<Familia_516MF> familias = new List<Familia_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT * FROM Familia_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Familia_516MF familia = new Familia_516MF
                    {
                        idPermiso_516MF = Convert.ToInt32(r["idFamilia_516MF"]),
                        nombre = r["nombreFamilia_516MF"].ToString()
                    };
                    familias.Add(familia);
                }
            }
            return familias;
        }
        public List<Familia_516MF> ObtenerFamilias_516MF()
        {
            List<Familia_516MF> listaFamilias = new List<Familia_516MF>();
            List<Patente_516MF> listaPermisos = new List<Patente_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Familia_516MF", con);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Familia_516MF familia = new Familia_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idFamilia_516MF"]),
                            nombre = r["nombreFamilia_516MF"].ToString()
                        };
                        listaFamilias.Add(familia);
                    }
                }

                cmd.CommandText = "SELECT * FROM Permiso_516MF";
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        listaPermisos.Add(new Patente_516MF
                        {
                            idPermiso_516MF = Convert.ToInt32(r["idPermiso_516MF"]),
                            nombre = r["nombrePermiso_516MF"].ToString()
                        });
                    }
                }

                cmd.CommandText = "SELECT * FROM FamiliaPermiso_516MF";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int codigoFamilia = Convert.ToInt32(reader["idFamilia_516MF"]);
                        int codigoPermiso = Convert.ToInt32(reader["idPermiso_516MF"]);
                        Familia_516MF familia = listaFamilias.FirstOrDefault(f => f.idPermiso_516MF == codigoFamilia);
                        Patente_516MF permiso = listaPermisos.FirstOrDefault(p => p.idPermiso_516MF == codigoPermiso);
                        if (familia != null && permiso != null)
                        {
                            familia.AgregarHijo(permiso);
                        }
                    }
                }

                cmd.CommandText = "SELECT * FROM FamiliaFamilia_516MF";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int codigoFamiliaPadre = Convert.ToInt32(reader["idFamilia_516MF"]);
                        int codigoFamiliaHijo = Convert.ToInt32(reader["idFamiliaRelacionado_516MF"]);
                        Familia_516MF familiaPadre = listaFamilias.FirstOrDefault(f => f.idPermiso_516MF == codigoFamiliaPadre);
                        Familia_516MF familiaHijo = listaFamilias.FirstOrDefault(f => f.idPermiso_516MF == codigoFamiliaHijo);
                        if (familiaPadre != null && familiaHijo != null)
                        {
                            familiaPadre.AgregarHijo(familiaHijo);
                        }
                    }
                }
                return listaFamilias;
            }
        }
        public void EliminarPermisoFamilia(Familia_516MF familia, PermisoComponente_516MF componente)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"DELETE FamiliaPermiso_516MF WHERE 
                                idFamilia_516MF = @idFamilia and idPermiso_516MF = @idPermiso", con);

                cmd.Parameters.AddWithValue("@idFamilia", familia.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idPermiso", componente.idPermiso_516MF);

                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarFamiliaFamilia(Familia_516MF familia, PermisoComponente_516MF componente)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"DELETE FamiliaFamilia_516MF WHERE 
                                idFamilia_516MF = @idFamilia and idFamiliaRelacionado_516MF = @idFamRelacion", con);

                cmd.Parameters.AddWithValue("@idFamilia", familia.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idFamRelacion", componente.idPermiso_516MF);

                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region PERFILES
        public void AgregarPermisoPerfil(Perfil_516MF perfil, PermisoComponente_516MF permiso)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO PermisoPerfil_516MF (idPerfil_516MF, idPermiso_516MF)
                         VALUES (@idPerfil, @idPermiso)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idPerfil", perfil.IdPerfil_516MF);
                cmd.Parameters.AddWithValue("@idPermiso", permiso.idPermiso_516MF);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void AgregarFamiliaPerfil(Perfil_516MF perfil, PermisoComponente_516MF familia)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"INSERT INTO FamiliaPerfil_516MF (idPerfil_516MF, idFamilia_516MF)
                         VALUES (@idPerfil, @idFamilia)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idPerfil", perfil.IdPerfil_516MF);
                cmd.Parameters.AddWithValue("@idFamilia", familia.idPermiso_516MF);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Perfil_516MF> ObtenerPerfiles()
        {
            List<Perfil_516MF> perfiles = new List<Perfil_516MF>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT * FROM Perfil_516MF", con);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Perfil_516MF familia = new Perfil_516MF
                    {
                        IdPerfil_516MF = Convert.ToInt32(r["idPerfil_516MF"]),
                        NombrePerfil_516MF = r["nombrePerfil_516MF"].ToString()
                    };
                    perfiles.Add(familia);
                }
            }
            return perfiles;
        }
        public void EliminarPerfil(Perfil_516MF perfil)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@idPerfil", perfil.IdPerfil_516MF);

                    cmd.CommandText = @"DELETE FROM FamiliaPerfil_516MF WHERE idPerfil_516MF = @idPerfil";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"DELETE FROM PermisoPerfil_516MF WHERE idPerfil_516MF = @idPerfil";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"DELETE FROM Perfil_516MF WHERE idPerfil_516MF = @idPerfil";
                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Error al eliminar la familia y sus relaciones: " + ex.Message, ex);
                }
            }
        }
        public void EliminarFamiliaPerfil(Perfil_516MF perfil, PermisoComponente_516MF permComponente)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"DELETE FamiliaPerfil_516MF WHERE 
                                idFamilia_516MF = @idFamilia and idPerfil_516MF = @idPerfil", con);

                cmd.Parameters.AddWithValue("@idFamilia", permComponente.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idPerfil", perfil.IdPerfil_516MF);

                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarPermisoPerfil(Perfil_516MF perfil, PermisoComponente_516MF permComponente)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"DELETE PermisoPerfil_516MF WHERE 
                                idPermiso_516MF = @idPermiso and idPerfil_516MF = @idPerfil", con);

                cmd.Parameters.AddWithValue("@idPermiso", permComponente.idPermiso_516MF);
                cmd.Parameters.AddWithValue("@idPerfil", perfil.IdPerfil_516MF);

                cmd.ExecuteNonQuery();
            }
        }
        #endregion
        

    }
}