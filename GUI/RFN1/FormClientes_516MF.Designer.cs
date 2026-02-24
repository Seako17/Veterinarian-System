namespace GUI_516MF
{
    partial class FormClientes_516MF
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMailEncrip = new TextBox();
            checkBox1 = new CheckBox();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            txtApellido = new TextBox();
            txtNomCliente = new TextBox();
            txtDNI = new TextBox();
            lblTel = new Label();
            lblMail = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblDNI = new Label();
            lblRaza = new Label();
            cmbRaza = new ComboBox();
            cmbSexo = new ComboBox();
            cmbEspecie = new ComboBox();
            lblSexo = new Label();
            lblEspecie = new Label();
            lblNombreMascota = new Label();
            txtNameMascota = new TextBox();
            btnMascota = new Button();
            btnCliente = new Button();
            lblMascotas = new Label();
            lblClientes = new Label();
            grillaMascotas = new DataGridView();
            grillaClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grillaMascotas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaClientes).BeginInit();
            SuspendLayout();
            // 
            // txtMailEncrip
            // 
            txtMailEncrip.Location = new Point(298, 405);
            txtMailEncrip.Name = "txtMailEncrip";
            txtMailEncrip.Size = new Size(139, 23);
            txtMailEncrip.TabIndex = 66;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(443, 410);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 65;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(96, 468);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(100, 23);
            txtTel.TabIndex = 64;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(96, 439);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 63;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(96, 410);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 62;
            // 
            // txtNomCliente
            // 
            txtNomCliente.Location = new Point(96, 381);
            txtNomCliente.Name = "txtNomCliente";
            txtNomCliente.Size = new Size(100, 23);
            txtNomCliente.TabIndex = 61;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(96, 348);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(100, 23);
            txtDNI.TabIndex = 60;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Location = new Point(36, 471);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(56, 15);
            lblTel.TabIndex = 59;
            lblTel.Text = "Teléfono:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(51, 442);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(39, 15);
            lblMail.TabIndex = 58;
            lblMail.Text = "Email:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(38, 413);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.TabIndex = 57;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(36, 384);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 56;
            lblNombre.Text = "Nombre:";
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(57, 355);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(33, 15);
            lblDNI.TabIndex = 55;
            lblDNI.Text = "DNI: ";
            // 
            // lblRaza
            // 
            lblRaza.AutoSize = true;
            lblRaza.Location = new Point(733, 469);
            lblRaza.Name = "lblRaza";
            lblRaza.Size = new Size(34, 15);
            lblRaza.TabIndex = 54;
            lblRaza.Text = "Raza:";
            // 
            // cmbRaza
            // 
            cmbRaza.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaza.FormattingEnabled = true;
            cmbRaza.Location = new Point(778, 466);
            cmbRaza.Name = "cmbRaza";
            cmbRaza.Size = new Size(121, 23);
            cmbRaza.TabIndex = 53;
            // 
            // cmbSexo
            // 
            cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Items.AddRange(new object[] { "Macho", "Hembra" });
            cmbSexo.Location = new Point(778, 428);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(121, 23);
            cmbSexo.TabIndex = 52;
            // 
            // cmbEspecie
            // 
            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecie.FormattingEnabled = true;
            cmbEspecie.Items.AddRange(new object[] { "Gato", "Perro" });
            cmbEspecie.Location = new Point(778, 387);
            cmbEspecie.Name = "cmbEspecie";
            cmbEspecie.Size = new Size(121, 23);
            cmbEspecie.TabIndex = 51;
            cmbEspecie.SelectedIndexChanged += cmbEspecie_Cambio_516MF;
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(733, 431);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(34, 15);
            lblSexo.TabIndex = 50;
            lblSexo.Text = "Sexo:";
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(718, 390);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(49, 15);
            lblEspecie.TabIndex = 49;
            lblEspecie.Text = "Especie:";
            // 
            // lblNombreMascota
            // 
            lblNombreMascota.AutoSize = true;
            lblNombreMascota.Location = new Point(713, 350);
            lblNombreMascota.Name = "lblNombreMascota";
            lblNombreMascota.Size = new Size(54, 15);
            lblNombreMascota.TabIndex = 48;
            lblNombreMascota.Text = "Nombre:";
            // 
            // txtNameMascota
            // 
            txtNameMascota.Location = new Point(778, 347);
            txtNameMascota.Name = "txtNameMascota";
            txtNameMascota.Size = new Size(121, 23);
            txtNameMascota.TabIndex = 47;
            // 
            // btnMascota
            // 
            btnMascota.Location = new Point(1092, 346);
            btnMascota.Name = "btnMascota";
            btnMascota.Size = new Size(101, 23);
            btnMascota.TabIndex = 46;
            btnMascota.Text = "Cargar mascota";
            btnMascota.UseVisualStyleBackColor = true;
            btnMascota.Click += btnMascota_Click;
            // 
            // btnCliente
            // 
            btnCliente.Location = new Point(423, 347);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(91, 23);
            btnCliente.TabIndex = 45;
            btnCliente.Text = "Cargar cliente";
            btnCliente.UseVisualStyleBackColor = true;
            btnCliente.Click += btnCliente_Click;
            // 
            // lblMascotas
            // 
            lblMascotas.AutoSize = true;
            lblMascotas.Font = new Font("Segoe UI", 15F);
            lblMascotas.Location = new Point(722, 20);
            lblMascotas.Name = "lblMascotas";
            lblMascotas.Size = new Size(198, 28);
            lblMascotas.TabIndex = 44;
            lblMascotas.Text = "Mascotas de [Cliente]";
            // 
            // lblClientes
            // 
            lblClientes.AutoSize = true;
            lblClientes.Font = new Font("Segoe UI", 15F);
            lblClientes.Location = new Point(32, 20);
            lblClientes.Name = "lblClientes";
            lblClientes.Size = new Size(80, 28);
            lblClientes.TabIndex = 43;
            lblClientes.Text = "Clientes";
            // 
            // grillaMascotas
            // 
            grillaMascotas.AllowUserToAddRows = false;
            grillaMascotas.AllowUserToDeleteRows = false;
            grillaMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaMascotas.Location = new Point(722, 51);
            grillaMascotas.MultiSelect = false;
            grillaMascotas.Name = "grillaMascotas";
            grillaMascotas.ReadOnly = true;
            grillaMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaMascotas.Size = new Size(476, 285);
            grillaMascotas.TabIndex = 42;
            // 
            // grillaClientes
            // 
            grillaClientes.AllowUserToAddRows = false;
            grillaClientes.AllowUserToDeleteRows = false;
            grillaClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaClientes.Location = new Point(38, 51);
            grillaClientes.MultiSelect = false;
            grillaClientes.Name = "grillaClientes";
            grillaClientes.ReadOnly = true;
            grillaClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaClientes.Size = new Size(476, 285);
            grillaClientes.TabIndex = 41;
            grillaClientes.CellMouseClick += grillaClientes_CellMouseClick;
            // 
            // FormClientes_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1233, 694);
            Controls.Add(txtMailEncrip);
            Controls.Add(checkBox1);
            Controls.Add(txtTel);
            Controls.Add(txtEmail);
            Controls.Add(txtApellido);
            Controls.Add(txtNomCliente);
            Controls.Add(txtDNI);
            Controls.Add(lblTel);
            Controls.Add(lblMail);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblDNI);
            Controls.Add(lblRaza);
            Controls.Add(cmbRaza);
            Controls.Add(cmbSexo);
            Controls.Add(cmbEspecie);
            Controls.Add(lblSexo);
            Controls.Add(lblEspecie);
            Controls.Add(lblNombreMascota);
            Controls.Add(txtNameMascota);
            Controls.Add(btnMascota);
            Controls.Add(btnCliente);
            Controls.Add(lblMascotas);
            Controls.Add(lblClientes);
            Controls.Add(grillaMascotas);
            Controls.Add(grillaClientes);
            Name = "FormClientes_516MF";
            Text = "FormClientes_516MF";
            FormClosed += FormClientes_516MF_FormClosed;
            Load += FormClientes_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaMascotas).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMailEncrip;
        private CheckBox checkBox1;
        private TextBox txtTel;
        private TextBox txtEmail;
        private TextBox txtApellido;
        private TextBox txtNomCliente;
        private TextBox txtDNI;
        private Label lblTel;
        private Label lblMail;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblDNI;
        private Label lblRaza;
        private ComboBox cmbRaza;
        private ComboBox cmbSexo;
        private ComboBox cmbEspecie;
        private Label lblSexo;
        private Label lblEspecie;
        private Label lblNombreMascota;
        private TextBox txtNameMascota;
        private Button btnMascota;
        private Button btnCliente;
        private Label lblMascotas;
        private Label lblClientes;
        private DataGridView grillaMascotas;
        private DataGridView grillaClientes;
    }
}