namespace GUI
{
    partial class MDI_516MF
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDI_516MF));
            menuStrip1 = new MenuStrip();
            itemAdmin = new ToolStripMenuItem();
            itemFrmUsuarios = new ToolStripMenuItem();
            itemPerfiles = new ToolStripMenuItem();
            itemGestPerfil = new ToolStripMenuItem();
            bakupRestoreToolStripMenuItem = new ToolStripMenuItem();
            itemAuditoria = new ToolStripMenuItem();
            itemMaestros = new ToolStripMenuItem();
            itemProductos = new ToolStripMenuItem();
            itemProdC = new ToolStripMenuItem();
            itemProveedores = new ToolStripMenuItem();
            itemClientes = new ToolStripMenuItem();
            itemUsuarios = new ToolStripMenuItem();
            itemLogin = new ToolStripMenuItem();
            itemLogout = new ToolStripMenuItem();
            itemCambiaClave = new ToolStripMenuItem();
            itemAtencionVet = new ToolStripMenuItem();
            itemConsultas = new ToolStripMenuItem();
            itemVender = new ToolStripMenuItem();
            itemFacturar = new ToolStripMenuItem();
            itemReportes = new ToolStripMenuItem();
            itemVentas = new ToolStripMenuItem();
            itemFactC = new ToolStripMenuItem();
            itemDash = new ToolStripMenuItem();
            itemCompras = new ToolStripMenuItem();
            itemSolicitud = new ToolStripMenuItem();
            itemOrdenCompra = new ToolStripMenuItem();
            itemRecepcion = new ToolStripMenuItem();
            itemPagar = new ToolStripMenuItem();
            itemAyuda = new ToolStripMenuItem();
            adminAyuda = new ToolStripMenuItem();
            MaestroAyuda = new ToolStripMenuItem();
            usuarioAyuda = new ToolStripMenuItem();
            atencionAyuda = new ToolStripMenuItem();
            consultaAyuda = new ToolStripMenuItem();
            ventaAyuda = new ToolStripMenuItem();
            compraAyuda = new ToolStripMenuItem();
            reporteAyuda = new ToolStripMenuItem();
            menuStrip2 = new MenuStrip();
            itemIdioma = new ToolStripMenuItem();
            cmbIdiomas = new ToolStripComboBox();
            menuStrip1.SuspendLayout();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Tan;
            menuStrip1.Items.AddRange(new ToolStripItem[] { itemAdmin, itemMaestros, itemUsuarios, itemAtencionVet, itemConsultas, itemVender, itemReportes, itemCompras, itemAyuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1190, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // itemAdmin
            // 
            itemAdmin.DropDownItems.AddRange(new ToolStripItem[] { itemFrmUsuarios, itemPerfiles, bakupRestoreToolStripMenuItem, itemAuditoria });
            itemAdmin.Name = "itemAdmin";
            itemAdmin.Size = new Size(58, 20);
            itemAdmin.Text = "ADMIN";
            // 
            // itemFrmUsuarios
            // 
            itemFrmUsuarios.Name = "itemFrmUsuarios";
            itemFrmUsuarios.Size = new Size(171, 22);
            itemFrmUsuarios.Text = "Gestionar usuarios";
            itemFrmUsuarios.Click += itemFrmUsuarios_Click;
            // 
            // itemPerfiles
            // 
            itemPerfiles.DropDownItems.AddRange(new ToolStripItem[] { itemGestPerfil });
            itemPerfiles.Name = "itemPerfiles";
            itemPerfiles.Size = new Size(171, 22);
            itemPerfiles.Text = "Perfiles";
            // 
            // itemGestPerfil
            // 
            itemGestPerfil.Name = "itemGestPerfil";
            itemGestPerfil.Size = new Size(171, 22);
            itemGestPerfil.Text = "Gestión de perfiles";
            itemGestPerfil.Click += itemGestiondePerfiles_Click;
            // 
            // bakupRestoreToolStripMenuItem
            // 
            bakupRestoreToolStripMenuItem.Name = "bakupRestoreToolStripMenuItem";
            bakupRestoreToolStripMenuItem.Size = new Size(171, 22);
            bakupRestoreToolStripMenuItem.Text = "Backup/Restore";
            bakupRestoreToolStripMenuItem.Click += itemBackRestore;
            // 
            // itemAuditoria
            // 
            itemAuditoria.Name = "itemAuditoria";
            itemAuditoria.Size = new Size(171, 22);
            itemAuditoria.Text = "Auditoría";
            itemAuditoria.Click += itemAuditoria_Click;
            // 
            // itemMaestros
            // 
            itemMaestros.DropDownItems.AddRange(new ToolStripItem[] { itemProductos, itemProdC, itemProveedores, itemClientes });
            itemMaestros.Name = "itemMaestros";
            itemMaestros.Size = new Size(79, 20);
            itemMaestros.Text = "MAESTROS";
            // 
            // itemProductos
            // 
            itemProductos.Name = "itemProductos";
            itemProductos.Size = new Size(141, 22);
            itemProductos.Text = "Productos";
            itemProductos.Click += itemProductos_Click;
            // 
            // itemProdC
            // 
            itemProdC.Name = "itemProdC";
            itemProdC.Size = new Size(141, 22);
            itemProdC.Text = "Productos_C";
            itemProdC.Click += itemProductos_C_Click;
            // 
            // itemProveedores
            // 
            itemProveedores.Name = "itemProveedores";
            itemProveedores.Size = new Size(141, 22);
            itemProveedores.Text = "Proveedores";
            itemProveedores.Click += itemProveedores_Click;
            // 
            // itemClientes
            // 
            itemClientes.Name = "itemClientes";
            itemClientes.Size = new Size(141, 22);
            itemClientes.Text = "Clientes";
            itemClientes.Click += itemClientes_Click;
            // 
            // itemUsuarios
            // 
            itemUsuarios.DropDownItems.AddRange(new ToolStripItem[] { itemLogin, itemLogout, itemCambiaClave });
            itemUsuarios.Name = "itemUsuarios";
            itemUsuarios.Size = new Size(74, 20);
            itemUsuarios.Text = "USUARIOS";
            // 
            // itemLogin
            // 
            itemLogin.Name = "itemLogin";
            itemLogin.Size = new Size(149, 22);
            itemLogin.Text = "Iniciar sesión";
            itemLogin.Click += itemLogin_Click;
            // 
            // itemLogout
            // 
            itemLogout.Name = "itemLogout";
            itemLogout.Size = new Size(149, 22);
            itemLogout.Text = "Cerrar sesión";
            itemLogout.Click += itemLogout_Click;
            // 
            // itemCambiaClave
            // 
            itemCambiaClave.Name = "itemCambiaClave";
            itemCambiaClave.Size = new Size(149, 22);
            itemCambiaClave.Text = "Cambiar clave";
            itemCambiaClave.Click += itemCambiaClave_Click;
            // 
            // itemAtencionVet
            // 
            itemAtencionVet.Name = "itemAtencionVet";
            itemAtencionVet.Size = new Size(77, 20);
            itemAtencionVet.Text = "ATENCION";
            itemAtencionVet.Click += itemAtencionVet_Click;
            // 
            // itemConsultas
            // 
            itemConsultas.Name = "itemConsultas";
            itemConsultas.Size = new Size(84, 20);
            itemConsultas.Text = "CONSULTAS";
            itemConsultas.Click += itemConsultas_Click;
            // 
            // itemVender
            // 
            itemVender.DropDownItems.AddRange(new ToolStripItem[] { itemFacturar });
            itemVender.Name = "itemVender";
            itemVender.Size = new Size(61, 20);
            itemVender.Text = "VENTAS";
            // 
            // itemFacturar
            // 
            itemFacturar.Name = "itemFacturar";
            itemFacturar.Size = new Size(117, 22);
            itemFacturar.Text = "Facturar";
            itemFacturar.Click += itemFacturar_Click;
            // 
            // itemReportes
            // 
            itemReportes.DropDownItems.AddRange(new ToolStripItem[] { itemVentas, itemFactC, itemDash });
            itemReportes.Name = "itemReportes";
            itemReportes.Size = new Size(73, 20);
            itemReportes.Text = "REPORTES";
            // 
            // itemVentas
            // 
            itemVentas.Name = "itemVentas";
            itemVentas.Size = new Size(131, 22);
            itemVentas.Text = "Ventas";
            itemVentas.Click += itemVentas_Click;
            // 
            // itemFactC
            // 
            itemFactC.Name = "itemFactC";
            itemFactC.Size = new Size(131, 22);
            itemFactC.Text = "Compras";
            itemFactC.Click += itemFactC_Click;
            // 
            // itemDash
            // 
            itemDash.Name = "itemDash";
            itemDash.Size = new Size(131, 22);
            itemDash.Text = "DashBoard";
            itemDash.Click += itemDash_Click;
            // 
            // itemCompras
            // 
            itemCompras.DropDownItems.AddRange(new ToolStripItem[] { itemSolicitud, itemOrdenCompra, itemRecepcion, itemPagar });
            itemCompras.Name = "itemCompras";
            itemCompras.Size = new Size(75, 20);
            itemCompras.Text = "COMPRAS";
            // 
            // itemSolicitud
            // 
            itemSolicitud.Name = "itemSolicitud";
            itemSolicitud.Size = new Size(209, 22);
            itemSolicitud.Text = "Solicitar Cotizaciones";
            itemSolicitud.Click += itemSolicitud_Click;
            // 
            // itemOrdenCompra
            // 
            itemOrdenCompra.Name = "itemOrdenCompra";
            itemOrdenCompra.Size = new Size(209, 22);
            itemOrdenCompra.Text = "Generar orden de compra";
            itemOrdenCompra.Click += itemOrdenCompra_Click;
            // 
            // itemRecepcion
            // 
            itemRecepcion.Name = "itemRecepcion";
            itemRecepcion.Size = new Size(209, 22);
            itemRecepcion.Text = "Recepcion";
            itemRecepcion.Click += itemRecepcion_Click;
            // 
            // itemPagar
            // 
            itemPagar.Name = "itemPagar";
            itemPagar.Size = new Size(209, 22);
            itemPagar.Text = "Pagar";
            itemPagar.Click += itemPagar_Click;
            // 
            // itemAyuda
            // 
            itemAyuda.DropDownItems.AddRange(new ToolStripItem[] { adminAyuda, MaestroAyuda, usuarioAyuda, atencionAyuda, consultaAyuda, ventaAyuda, compraAyuda, reporteAyuda });
            itemAyuda.Name = "itemAyuda";
            itemAyuda.Size = new Size(57, 20);
            itemAyuda.Text = "AYUDA";
            // 
            // adminAyuda
            // 
            adminAyuda.Name = "adminAyuda";
            adminAyuda.Size = new Size(180, 22);
            adminAyuda.Text = "ADMIN";
            adminAyuda.Click += adminAyuda_Click;
            // 
            // MaestroAyuda
            // 
            MaestroAyuda.Name = "MaestroAyuda";
            MaestroAyuda.Size = new Size(180, 22);
            MaestroAyuda.Text = "maestros";
            MaestroAyuda.Click += MaestroAyuda_Click;
            // 
            // usuarioAyuda
            // 
            usuarioAyuda.Name = "usuarioAyuda";
            usuarioAyuda.Size = new Size(180, 22);
            usuarioAyuda.Text = "usuarios";
            usuarioAyuda.Click += usuarioAyuda_Click;
            // 
            // atencionAyuda
            // 
            atencionAyuda.Name = "atencionAyuda";
            atencionAyuda.Size = new Size(180, 22);
            atencionAyuda.Text = "atencion";
            atencionAyuda.Click += atencionAyuda_Click;
            // 
            // consultaAyuda
            // 
            consultaAyuda.Name = "consultaAyuda";
            consultaAyuda.Size = new Size(180, 22);
            consultaAyuda.Text = "consultas";
            consultaAyuda.Click += consultaAyuda_Click;
            // 
            // ventaAyuda
            // 
            ventaAyuda.Name = "ventaAyuda";
            ventaAyuda.Size = new Size(180, 22);
            ventaAyuda.Text = "ventas";
            ventaAyuda.Click += ventaAyuda_Click;
            // 
            // compraAyuda
            // 
            compraAyuda.Name = "compraAyuda";
            compraAyuda.Size = new Size(180, 22);
            compraAyuda.Text = "compras";
            compraAyuda.Click += compraAyuda_Click;
            // 
            // reporteAyuda
            // 
            reporteAyuda.Name = "reporteAyuda";
            reporteAyuda.Size = new Size(180, 22);
            reporteAyuda.Text = "reportes";
            reporteAyuda.Click += reporteAyuda_Click;
            // 
            // menuStrip2
            // 
            menuStrip2.Dock = DockStyle.Bottom;
            menuStrip2.Items.AddRange(new ToolStripItem[] { itemIdioma, cmbIdiomas });
            menuStrip2.Location = new Point(0, 577);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(1190, 27);
            menuStrip2.TabIndex = 3;
            menuStrip2.Text = "menuStrip2";
            // 
            // itemIdioma
            // 
            itemIdioma.Name = "itemIdioma";
            itemIdioma.Size = new Size(56, 23);
            itemIdioma.Text = "Idioma";
            // 
            // cmbIdiomas
            // 
            cmbIdiomas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdiomas.Items.AddRange(new object[] { "Ingles", "Español" });
            cmbIdiomas.Name = "cmbIdiomas";
            cmbIdiomas.Size = new Size(121, 23);
            cmbIdiomas.SelectedIndexChanged += toolStripComboBox1_SelectedIndexChanged;
            // 
            // MDI_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1190, 604);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MDI_516MF";
            Text = "Vital Pet";
            FormClosing += MDI_516MF_FormClosing;
            Load += MDI_516MF_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem itemAdmin;
        private ToolStripMenuItem itemFrmUsuarios;
        private ToolStripMenuItem itemMaestros;
        private ToolStripMenuItem itemPerfiles;
        private ToolStripMenuItem itemUsuarios;
        private ToolStripMenuItem itemLogin;
        private ToolStripMenuItem itemLogout;
        private ToolStripMenuItem itemCambiaClave;
        private ToolStripMenuItem itemAtencionVet;
        private ToolStripMenuItem itemVender;
        private ToolStripMenuItem itemReportes;
        private ToolStripMenuItem itemAyuda;
        private ToolStripMenuItem itemProductos;
        private ToolStripMenuItem itemProveedores;
        private ToolStripMenuItem itemConsultas;
        private MenuStrip menuStrip2;
        private ToolStripComboBox cmbIdiomas;
        private ToolStripMenuItem itemIdioma;
        private ToolStripMenuItem itemFacturar;
        private ToolStripMenuItem itemClientes;
        private ToolStripMenuItem itemGestPerfil;
        private ToolStripMenuItem itemVentas;
        private ToolStripMenuItem bakupRestoreToolStripMenuItem;
        private ToolStripMenuItem itemAuditoria;
        private ToolStripMenuItem itemProdC;
        private ToolStripMenuItem itemCompras;
        private ToolStripMenuItem itemSolicitud;
        private ToolStripMenuItem itemOrdenCompra;
        private ToolStripMenuItem itemRecepcion;
        private ToolStripMenuItem itemPagar;
        private ToolStripMenuItem itemFactC;
        private ToolStripMenuItem itemDash;
        private ToolStripMenuItem adminAyuda;
        private ToolStripMenuItem MaestroAyuda;
        private ToolStripMenuItem usuarioAyuda;
        private ToolStripMenuItem atencionAyuda;
        private ToolStripMenuItem consultaAyuda;
        private ToolStripMenuItem ventaAyuda;
        private ToolStripMenuItem compraAyuda;
        private ToolStripMenuItem reporteAyuda;
    }
}
