namespace GUI_516MF.ServicioUsuario
{
    partial class FormBitacora_516MF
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
            grillaBitacora = new DataGridView();
            txtNombre = new TextBox();
            txtDNI = new TextBox();
            lblNombre = new Label();
            lblDNI = new Label();
            lblModulo = new Label();
            cmboxModulo = new ComboBox();
            cmboxEvento = new ComboBox();
            lblEvento = new Label();
            lblInicio = new Label();
            dateInicio = new DateTimePicker();
            dateFin = new DateTimePicker();
            lblFin = new Label();
            btnAplicar = new Button();
            btnLimpiar = new Button();
            checkBox1 = new CheckBox();
            comboBox1 = new ComboBox();
            lblCritical = new Label();
            lblUsuario = new Label();
            cmBoxUser = new ComboBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)grillaBitacora).BeginInit();
            SuspendLayout();
            // 
            // grillaBitacora
            // 
            grillaBitacora.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaBitacora.Location = new Point(31, 24);
            grillaBitacora.MultiSelect = false;
            grillaBitacora.Name = "grillaBitacora";
            grillaBitacora.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaBitacora.Size = new Size(583, 285);
            grillaBitacora.TabIndex = 0;
            grillaBitacora.CellMouseClick += grillaBitacora_CellMouseClick;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(235, 329);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(448, 329);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(100, 23);
            txtDNI.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(170, 334);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre:";
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(412, 332);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(30, 15);
            lblDNI.TabIndex = 4;
            lblDNI.Text = "DNI:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(73, 416);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(49, 15);
            lblModulo.TabIndex = 5;
            lblModulo.Text = "Modulo";
            // 
            // cmboxModulo
            // 
            cmboxModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmboxModulo.FormattingEnabled = true;
            cmboxModulo.Location = new Point(132, 413);
            cmboxModulo.Name = "cmboxModulo";
            cmboxModulo.Size = new Size(121, 23);
            cmboxModulo.TabIndex = 6;
            cmboxModulo.SelectedIndexChanged += cmbBoxModulo_CambioItem;
            // 
            // cmboxEvento
            // 
            cmboxEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmboxEvento.FormattingEnabled = true;
            cmboxEvento.Location = new Point(132, 460);
            cmboxEvento.Name = "cmboxEvento";
            cmboxEvento.Size = new Size(121, 23);
            cmboxEvento.TabIndex = 8;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Location = new Point(73, 463);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(43, 15);
            lblEvento.TabIndex = 7;
            lblEvento.Text = "Evento";
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(360, 463);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(36, 15);
            lblInicio.TabIndex = 9;
            lblInicio.Text = "Inicio";
            // 
            // dateInicio
            // 
            dateInicio.Location = new Point(412, 457);
            dateInicio.Name = "dateInicio";
            dateInicio.Size = new Size(200, 23);
            dateInicio.TabIndex = 10;
            // 
            // dateFin
            // 
            dateFin.Location = new Point(412, 504);
            dateFin.Name = "dateFin";
            dateFin.Size = new Size(200, 23);
            dateFin.TabIndex = 12;
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(373, 510);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(23, 15);
            lblFin.TabIndex = 11;
            lblFin.Text = "Fin";
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(646, 67);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(75, 23);
            btnAplicar.TabIndex = 13;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(646, 119);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(646, 181);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 15;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            comboBox1.Location = new Point(412, 413);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 16;
            // 
            // lblCritical
            // 
            lblCritical.AutoSize = true;
            lblCritical.Location = new Point(338, 416);
            lblCritical.Name = "lblCritical";
            lblCritical.Size = new Size(58, 15);
            lblCritical.TabIndex = 17;
            lblCritical.Text = "Criticidad";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(69, 510);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 19;
            lblUsuario.Text = "Usuario";
            // 
            // cmBoxUser
            // 
            cmBoxUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmBoxUser.FormattingEnabled = true;
            cmBoxUser.Location = new Point(132, 507);
            cmBoxUser.Name = "cmBoxUser";
            cmBoxUser.Size = new Size(121, 23);
            cmBoxUser.TabIndex = 18;
            // 
            // button1
            // 
            button1.Location = new Point(646, 267);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 20;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnImprimir_Click;
            // 
            // FormBitacora_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1102, 629);
            Controls.Add(button1);
            Controls.Add(lblUsuario);
            Controls.Add(cmBoxUser);
            Controls.Add(lblCritical);
            Controls.Add(comboBox1);
            Controls.Add(checkBox1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAplicar);
            Controls.Add(dateFin);
            Controls.Add(lblFin);
            Controls.Add(dateInicio);
            Controls.Add(lblInicio);
            Controls.Add(cmboxEvento);
            Controls.Add(lblEvento);
            Controls.Add(cmboxModulo);
            Controls.Add(lblModulo);
            Controls.Add(lblDNI);
            Controls.Add(lblNombre);
            Controls.Add(txtDNI);
            Controls.Add(txtNombre);
            Controls.Add(grillaBitacora);
            Name = "FormBitacora_516MF";
            Text = "FormBitacora_516MF";
            FormClosed += FormBitacora_516MF_FormClosed;
            Load += FormBitacora_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaBitacora).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaBitacora;
        private TextBox txtNombre;
        private TextBox txtDNI;
        private Label lblNombre;
        private Label lblDNI;
        private Label lblModulo;
        private ComboBox cmboxModulo;
        private ComboBox cmboxEvento;
        private Label lblEvento;
        private Label lblInicio;
        private DateTimePicker dateInicio;
        private DateTimePicker dateFin;
        private Label lblFin;
        private Button btnAplicar;
        private Button btnLimpiar;
        private CheckBox checkBox1;
        private ComboBox comboBox1;
        private Label lblCritical;
        private Label lblUsuario;
        private ComboBox cmBoxUser;
        private Button button1;
    }
}