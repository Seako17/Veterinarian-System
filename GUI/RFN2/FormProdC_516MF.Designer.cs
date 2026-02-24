namespace GUI_516MF.RFN2
{
    partial class FormProdC_516MF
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
            grillaProdC = new DataGridView();
            dateFin = new DateTimePicker();
            lblFin = new Label();
            dateInicio = new DateTimePicker();
            lblInicio = new Label();
            btnLimpiar = new Button();
            btnAplicar = new Button();
            comboBox1 = new ComboBox();
            lblCod = new Label();
            btnActivar = new Button();
            btnSalir = new Button();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)grillaProdC).BeginInit();
            SuspendLayout();
            // 
            // grillaProdC
            // 
            grillaProdC.AllowUserToAddRows = false;
            grillaProdC.AllowUserToDeleteRows = false;
            grillaProdC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProdC.Location = new Point(25, 12);
            grillaProdC.MultiSelect = false;
            grillaProdC.Name = "grillaProdC";
            grillaProdC.ReadOnly = true;
            grillaProdC.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProdC.Size = new Size(757, 285);
            grillaProdC.TabIndex = 0;
            // 
            // dateFin
            // 
            dateFin.Location = new Point(158, 404);
            dateFin.Name = "dateFin";
            dateFin.Size = new Size(200, 23);
            dateFin.TabIndex = 16;
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(119, 410);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(23, 15);
            lblFin.TabIndex = 15;
            lblFin.Text = "Fin";
            // 
            // dateInicio
            // 
            dateInicio.Location = new Point(158, 357);
            dateInicio.Name = "dateInicio";
            dateInicio.Size = new Size(200, 23);
            dateInicio.TabIndex = 14;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(106, 363);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(36, 15);
            lblInicio.TabIndex = 13;
            lblInicio.Text = "Inicio";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(462, 360);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(462, 308);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(75, 23);
            btnAplicar.TabIndex = 17;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(158, 308);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 19;
            // 
            // lblCod
            // 
            lblCod.AutoSize = true;
            lblCod.Location = new Point(61, 311);
            lblCod.Name = "lblCod";
            lblCod.Size = new Size(81, 15);
            lblCod.TabIndex = 20;
            lblCod.Text = "Cod Producto";
            // 
            // btnActivar
            // 
            btnActivar.Location = new Point(602, 308);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(75, 23);
            btnActivar.TabIndex = 21;
            btnActivar.Text = "Activar";
            btnActivar.UseVisualStyleBackColor = true;
            btnActivar.Click += btnActivar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(602, 360);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 22;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(212, 447);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 23;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // FormProdC_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1171, 618);
            Controls.Add(checkBox1);
            Controls.Add(btnSalir);
            Controls.Add(btnActivar);
            Controls.Add(lblCod);
            Controls.Add(comboBox1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAplicar);
            Controls.Add(dateFin);
            Controls.Add(lblFin);
            Controls.Add(dateInicio);
            Controls.Add(lblInicio);
            Controls.Add(grillaProdC);
            Name = "FormProdC_516MF";
            Text = "FormProdC_516MF";
            FormClosed += FormProdC_516MF_FormClosed;
            Load += FormProdC_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaProdC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaProdC;
        private DateTimePicker dateFin;
        private Label lblFin;
        private DateTimePicker dateInicio;
        private Label lblInicio;
        private Button btnLimpiar;
        private Button btnAplicar;
        private ComboBox comboBox1;
        private Label lblCod;
        private Button btnActivar;
        private Button btnSalir;
        private CheckBox checkBox1;
    }
}