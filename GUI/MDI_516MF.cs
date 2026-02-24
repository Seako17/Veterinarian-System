using BLL;
using BLL_516MF;
using DAL_516MF;
using GUI_516MF;
using GUI_516MF.RFN2;
using GUI_516MF.ServicioUsuario;
using Servicios.Singleton;
using Servicios_516MF.Composite;
using Servicios_516MF.Observer;
using System.Diagnostics;

namespace GUI
{
    public partial class MDI_516MF : Form, IObserverIdioma_516MF
    {
        MainForm_516MF frmMain; FormBitacora_516MF frmBitacora; FormBackRestore_516MF frmBackRestore;
        FormUsuarios_516MF frmUsers; CambiaClaveForm_516MF frmClaveChg; FormLogin_516MF frmLogin; FormPerfiles_516MF frmPerfiles; FormRecuperar_516MF frmRecuperar;
        FormProveedor_516MF frmProveedor; FormProdC_516MF frmProdC; FormProducto_516MF frmProductos; FormClientes_516MF frmClientes;
        FormConsultas_516MF frmConsultas; FormAtenciones_516MF frmAtenciones;
        FormCobro_516MF frmCobro; FormFacturas_516MF frmFacturas; FormFacturaCompras_516MF frmFacturaCompras; Dashboard frmDash;
        FormSolicitud_516MF frmSolicitud; FormRecepcion_516MF frmRecepcion; FormOrdenCompra_516MF frmOrden; FormPago_516MF frmPago;
        BLLUsuario_516MF _bllUsuario; BLLPerfil_516MF _bllPerfil; BLLDV_516MF _bllDV;

        #region "FORM"
        public MDI_516MF()
        {
            InitializeComponent();
            this.IsMdiContainer = true;

            _bllPerfil = new BLLPerfil_516MF();

            frmMain = new MainForm_516MF();
            frmMain.MdiParent = this;
            frmMain.Dock = DockStyle.Fill;
            frmMain.Show();

            Idioma_516MF.Attach_516MF(this);
            GestionIdioma_516MF.CargaLenguaje_516MF("es");
            _bllUsuario = new BLLUsuario_516MF(); _bllDV = new BLLDV_516MF();
        }
        private void MDI_516MF_Load(object sender, EventArgs e)
        {
            ActualizarItems();
            #region privado
            //_bllUsuario.CrearUsuario_516MF("46030516", "Marco", "Fridrich", "admin@mail.com", "Superadmin");
            #endregion
            if (SessionManager_516MF.Instancia.User != null)
            {
                if (SessionManager_516MF.Instancia.User.Idioma_516MF != null)
                {
                    GestionIdioma_516MF.CargaLenguaje_516MF(SessionManager_516MF.Instancia.User.Idioma_516MF);
                }
            }
        }
        public void ActualizarItems()
        {
            var inconsistencias = _bllDV.Comparar_516MF();

            if (inconsistencias.Count > 0)
            {
                DeshabilitarItems();
                return;
            }

            if (SessionManager_516MF.Instancia.Logueado_516MF())
            {
                var usuario = SessionManager_516MF.Instancia.User;
                var perfil = _bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x => x.IdPerfil_516MF == usuario.Perfil_516MF);

                if (perfil.ContieneNombre("Consultas"))
                {
                    itemConsultas.Enabled = true;
                }
                if (perfil.ContieneNombre("Clientes"))
                {
                    itemClientes.Enabled = true;
                }
                if (perfil.ContieneNombre("Productos"))
                {
                    itemProductos.Enabled = true;
                    itemProdC.Enabled = true;
                }
                if (perfil.ContieneNombre("Proveedores"))
                {
                    itemProveedores.Enabled = true;
                }
                if (perfil.ContieneNombre("Facturar"))
                {
                    itemFacturar.Enabled = true;
                }
                if (perfil.ContieneNombre("Ventas"))
                {
                    itemVentas.Enabled = true;
                }
                if (perfil.ContieneNombre("ADMIN"))
                {
                    itemAdmin.Enabled = true;
                }
                if (perfil.ContieneNombre("Atenciones"))
                {
                    itemAtencionVet.Enabled = true;
                }
                if (perfil.ContieneNombre("Compras"))
                {
                    itemCompras.Enabled = true;
                    itemSolicitud.Enabled = true;
                    itemOrdenCompra.Enabled = true;
                    itemPagar.Enabled = true;
                    itemFactC.Enabled = true;
                    itemDash.Enabled = true;
                }
                if (perfil.ContieneNombre("Recepcion"))
                {
                    itemCompras.Enabled = true;
                    itemRecepcion.Enabled = true;
                }

                if (SessionManager_516MF.Instancia.User.Idioma_516MF != null && SessionManager_516MF.Instancia.User.Idioma_516MF != string.Empty) GestionIdioma_516MF.CargaLenguaje_516MF(SessionManager_516MF.Instancia.User.Idioma_516MF);
            }
            else
            {
                DeshabilitarItems();
            }
        }
        private void DeshabilitarItems()
        {
            itemConsultas.Enabled = false;
            itemClientes.Enabled = false;
            itemProductos.Enabled = false;
            itemProdC.Enabled = false;
            itemProveedores.Enabled = false;
            itemFacturar.Enabled = false;
            itemVentas.Enabled = false;
            itemAdmin.Enabled = false;
            itemAtencionVet.Enabled = false;
            itemCompras.Enabled = false;
            itemSolicitud.Enabled = false;
            itemOrdenCompra.Enabled = false;
            itemRecepcion.Enabled = false;
            itemDash.Enabled = false;
            itemPagar.Enabled = false;
            itemFactC.Enabled = false;
        }
        public void UpdateIdioma_516MF()
        {
            itemAdmin.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.admin");
            itemAuditoria.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.auditoria");
            itemFrmUsuarios.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.gestionarUsuarios");
            itemPerfiles.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.perfiles");
            itemGestPerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.items.gestionPerfil");
            itemVentas.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.ventas");
            itemFacturar.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.facturar");
            itemFactC.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.compras");
            ///////////////////////////////////////////////////////////////////////
            itemMaestros.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.maestros");
            itemProductos.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.productos");
            itemProdC.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.productos_C");
            itemProveedores.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.proveedores");
            itemClientes.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.clientes");
            itemUsuarios.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.usuarios");
            itemLogin.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.login");
            itemLogout.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.logout");
            itemCambiaClave.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.cambiarClave");
            itemAtencionVet.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.atencionVet");
            itemConsultas.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.atencionRecep");
            itemVender.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.Ventas");
            itemReportes.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.reportes");
            itemCompras.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.Compras");
            itemOrdenCompra.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.ordenCompra");
            itemRecepcion.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.recepcion");
            itemSolicitud.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.solicitud");
            itemPagar.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.pago");
            itemAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.ayuda");
            itemIdioma.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.idioma");
            ///////////////////////////////////////////////////////////////////////    
            MaestroAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.maestros");
            usuarioAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.usuarios");
            atencionAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.atencionVet");
            consultaAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.atencionRecep");
            ventaAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.Ventas");
            compraAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.Compras");
            reporteAyuda.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.reportes");
            ///////////////////////////////////////////////////////////////////////
            cmbIdiomas.Items.Clear();
            var idiomas = new string[]
            {
                GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.comboBoxItems[0]"),
                GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.comboBoxItems[1]")
            };
            cmbIdiomas.Items.AddRange(idiomas);
        }
        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var idioma = string.Empty;
            if (cmbIdiomas.SelectedItem.ToString() == "Español" || cmbIdiomas.SelectedItem.ToString() == "Spanish")
            {
                idioma = "es";
            }
            else if (cmbIdiomas.SelectedItem.ToString() == "Ingles" || cmbIdiomas.SelectedItem.ToString() == "English")
            {
                idioma = "en";
            }

            GestionIdioma_516MF.CargaLenguaje_516MF(idioma);

            if (SessionManager_516MF.Instancia.Logueado_516MF())
            {
                SessionManager_516MF.Instancia.Idioma_516MF = GestionIdioma_516MF._idioma;
            }
        }
        private void MDI_516MF_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SessionManager_516MF.Instancia.Logueado_516MF()) _bllUsuario.LogOut_516MF();
        }
        #endregion

        #region "Item Usuarios"
        private void itemLogout_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), "", MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _bllUsuario.LogOut_516MF();

                    foreach (Form x in MdiChildren)
                    {
                        if (x is not MainForm_516MF)
                        {
                            x.Close();
                        }
                    }
                    GestionIdioma_516MF.CargaLenguaje_516MF("es");
                }
                ActualizarItems();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }

        }
        private void itemCambiaClave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SessionManager_516MF.Instancia.Logueado_516MF()) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.sesionNoIniciada"));

                if (frmClaveChg != null)
                {
                    frmClaveChg.Close();
                }

                frmClaveChg = new CambiaClaveForm_516MF();
                frmClaveChg.MdiParent = this;
                frmClaveChg.Show();
                frmClaveChg.UpdateIdioma_516MF();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void itemLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (frmLogin != null)
                {
                    frmLogin.Close();
                }

                frmLogin = new FormLogin_516MF();
                frmLogin.MdiParent = this;
                frmLogin.Show();
                frmLogin.UpdateIdioma_516MF();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion

        #region "Item Formularios"
        private void itemFrmUsuarios_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmUsers);
        }
        private void itemConsultas_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmConsultas);
        }
        private void itemAtencionVet_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmAtenciones);
        }
        private void itemProductos_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmProductos);
        }
        private void itemFacturar_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmCobro);
        }
        private void itemClientes_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmClientes);
        }
        private void itemGestiondePerfiles_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmPerfiles);
        }
        private void itemVentas_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmFacturas);
        }
        private void itemAuditoria_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmBitacora);
        }
        private void itemProveedores_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmProveedor);
        }
        private void itemBackRestore(object sender, EventArgs e)
        {
            AbrirForm(ref frmBackRestore);
        }
        private void itemProductos_C_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmProdC);
        }
        private void itemSolicitud_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmSolicitud);
        }
        private void itemRecepcion_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmRecepcion);
        }

        private void itemOrdenCompra_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmOrden);
        }

        private void itemPagar_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmPago);
        }

        private void itemFactC_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmFacturaCompras);
        }

        private void itemAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Manual_EN.pdf" : "Manual_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void itemDash_Click(object sender, EventArgs e)
        {
            AbrirForm(ref frmDash);
        }

        private void adminAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Admin_EN.pdf" : "Admin_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void MaestroAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Maestro_EN.pdf" : "Maestro_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void usuarioAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Usuario_EN.pdf" : "Usuario_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void atencionAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Atencion_EN.pdf" : "Atencion_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void consultaAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Consulta_EN.pdf" : "Consulta_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void ventaAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Venta_EN.pdf" : "Venta_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void compraAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Compra_EN.pdf" : "Compra_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        private void reporteAyuda_Click(object sender, EventArgs e)
        {
            var idioma = GestionIdioma_516MF._idioma;
            string nombreArchivo = idioma == "en" ? "Reporte_EN.pdf" : "Reporte_ES.pdf";

            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox_516MF.Show("No existe", "Error", MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Funcion
        private void AbrirForm<T>(ref T instancia) where T : Form, new()
        {
            if (instancia != null && !instancia.IsDisposed) instancia.Close();

            instancia = new T();
            instancia.MdiParent = this;
            instancia.Show();
            instancia.GetType().GetMethod("UpdateIdioma_516MF").Invoke(instancia, null);
        }
        #endregion
    }
}