namespace GUI
{
    partial class FormUsuarios_516MF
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
            grillaUsuarios = new DataGridView();
            btnCrear = new Button();
            btnDesbloquear = new Button();
            btnModif = new Button();
            btnAltAct = new Button();
            btnApli = new Button();
            btnCancel = new Button();
            btnSalir = new Button();
            txtDNI = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            cmboxRoles = new ComboBox();
            lblDNI = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblRol = new Label();
            txtMsj = new TextBox();
            lblUsuarios = new Label();
            rdButtonAct = new RadioButton();
            rdButtonAll = new RadioButton();
            txtEmail = new TextBox();
            lblEmail = new Label();
            ((System.ComponentModel.ISupportInitialize)grillaUsuarios).BeginInit();
            SuspendLayout();
            // 
            // grillaUsuarios
            // 
            grillaUsuarios.AllowUserToAddRows = false;
            grillaUsuarios.AllowUserToDeleteRows = false;
            grillaUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaUsuarios.Location = new Point(75, 41);
            grillaUsuarios.Name = "grillaUsuarios";
            grillaUsuarios.ReadOnly = true;
            grillaUsuarios.Size = new Size(542, 285);
            grillaUsuarios.TabIndex = 0;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(723, 41);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(105, 42);
            btnCrear.TabIndex = 1;
            btnCrear.Text = "CREAR";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnDesbloquear
            // 
            btnDesbloquear.Location = new Point(723, 98);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new Size(105, 42);
            btnDesbloquear.TabIndex = 2;
            btnDesbloquear.Text = "DESBLOQUEAR";
            btnDesbloquear.UseVisualStyleBackColor = true;
            btnDesbloquear.Click += btnDesbloquear_Click;
            // 
            // btnModif
            // 
            btnModif.Location = new Point(723, 155);
            btnModif.Name = "btnModif";
            btnModif.Size = new Size(105, 42);
            btnModif.TabIndex = 3;
            btnModif.Text = "MODIFICAR";
            btnModif.UseVisualStyleBackColor = true;
            btnModif.Click += btnModif_Click;
            // 
            // btnAltAct
            // 
            btnAltAct.Location = new Point(723, 212);
            btnAltAct.Name = "btnAltAct";
            btnAltAct.Size = new Size(105, 42);
            btnAltAct.TabIndex = 4;
            btnAltAct.Text = "ACT/DESAC";
            btnAltAct.UseVisualStyleBackColor = true;
            btnAltAct.Click += btnAltAct_Click;
            // 
            // btnApli
            // 
            btnApli.Location = new Point(723, 269);
            btnApli.Name = "btnApli";
            btnApli.Size = new Size(105, 42);
            btnApli.TabIndex = 5;
            btnApli.Text = "APLICAR";
            btnApli.UseVisualStyleBackColor = true;
            btnApli.Click += btnApli_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(723, 326);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(105, 42);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(723, 383);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(105, 42);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtDNI
            // 
            txtDNI.BackColor = Color.White;
            txtDNI.Location = new Point(75, 337);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(121, 23);
            txtDNI.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.Location = new Point(75, 375);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(121, 23);
            txtNombre.TabIndex = 9;
            // 
            // txtApellido
            // 
            txtApellido.BackColor = Color.White;
            txtApellido.Location = new Point(75, 416);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(121, 23);
            txtApellido.TabIndex = 10;
            // 
            // cmboxRoles
            // 
            cmboxRoles.BackColor = Color.White;
            cmboxRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmboxRoles.FormattingEnabled = true;
            cmboxRoles.Items.AddRange(new object[] { "Veterinario", "Recepcionista", "Almacenero", "Adminstrador" });
            cmboxRoles.Location = new Point(75, 498);
            cmboxRoles.Name = "cmboxRoles";
            cmboxRoles.Size = new Size(121, 23);
            cmboxRoles.TabIndex = 11;
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(39, 340);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(30, 15);
            lblDNI.TabIndex = 12;
            lblDNI.Text = "DNI:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 378);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 13;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(15, 419);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.TabIndex = 14;
            lblApellido.Text = "Apellido:";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(42, 501);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(27, 15);
            lblRol.TabIndex = 15;
            lblRol.Text = "Rol:";
            // 
            // txtMsj
            // 
            txtMsj.BackColor = Color.White;
            txtMsj.Location = new Point(310, 340);
            txtMsj.Name = "txtMsj";
            txtMsj.ReadOnly = true;
            txtMsj.Size = new Size(196, 23);
            txtMsj.TabIndex = 16;
            txtMsj.Text = "Modo consulta";
            // 
            // lblUsuarios
            // 
            lblUsuarios.AutoSize = true;
            lblUsuarios.Font = new Font("Segoe UI", 15F);
            lblUsuarios.Location = new Point(75, 10);
            lblUsuarios.Name = "lblUsuarios";
            lblUsuarios.Size = new Size(87, 28);
            lblUsuarios.TabIndex = 17;
            lblUsuarios.Text = "Usuarios";
            // 
            // rdButtonAct
            // 
            rdButtonAct.AutoSize = true;
            rdButtonAct.Checked = true;
            rdButtonAct.Location = new Point(349, 16);
            rdButtonAct.Name = "rdButtonAct";
            rdButtonAct.Size = new Size(64, 19);
            rdButtonAct.TabIndex = 18;
            rdButtonAct.TabStop = true;
            rdButtonAct.Text = "Activos";
            rdButtonAct.UseVisualStyleBackColor = true;
            rdButtonAct.CheckedChanged += RadioButtons_CheckedChanged;
            // 
            // rdButtonAll
            // 
            rdButtonAll.AutoSize = true;
            rdButtonAll.Location = new Point(474, 15);
            rdButtonAll.Name = "rdButtonAll";
            rdButtonAll.Size = new Size(57, 19);
            rdButtonAll.TabIndex = 19;
            rdButtonAll.Text = "Todos";
            rdButtonAll.UseVisualStyleBackColor = true;
            rdButtonAll.CheckedChanged += RadioButtons_CheckedChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(75, 458);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(121, 23);
            txtEmail.TabIndex = 20;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 461);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 21;
            lblEmail.Text = "Email:";
            // 
            // FormUsuarios_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(963, 595);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(grillaUsuarios);
            Controls.Add(txtMsj);
            Controls.Add(rdButtonAll);
            Controls.Add(txtApellido);
            Controls.Add(btnSalir);
            Controls.Add(cmboxRoles);
            Controls.Add(lblRol);
            Controls.Add(txtNombre);
            Controls.Add(btnCancel);
            Controls.Add(lblDNI);
            Controls.Add(lblUsuarios);
            Controls.Add(btnCrear);
            Controls.Add(btnApli);
            Controls.Add(txtDNI);
            Controls.Add(lblApellido);
            Controls.Add(btnDesbloquear);
            Controls.Add(btnAltAct);
            Controls.Add(lblNombre);
            Controls.Add(rdButtonAct);
            Controls.Add(btnModif);
            Name = "FormUsuarios_516MF";
            Text = "FormUsuarios_516MF";
            Load += FormUsuarios_516MF_Load;
            Resize += FormUsuarios_516MF_Resize;
            ((System.ComponentModel.ISupportInitialize)grillaUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaUsuarios;
        private Button btnCrear;
        private Button btnDesbloquear;
        private Button btnModif;
        private Button btnAltAct;
        private Button btnApli;
        private Button btnCancel;
        private Button btnSalir;
        private TextBox txtDNI;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private ComboBox cmboxRoles;
        private Label lblDNI;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblRol;
        private TextBox txtMsj;
        private Label lblUsuarios;
        private RadioButton rdButtonAct;
        private RadioButton rdButtonAll;
        private TextBox txtEmail;
        private Label lblEmail;
    }
}