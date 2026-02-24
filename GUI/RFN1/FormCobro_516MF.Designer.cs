namespace GUI_516MF
{
    partial class FormCobro_516MF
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
            grillaAtenciones = new DataGridView();
            btnCobrar = new Button();
            grillaProductosAtencion = new DataGridView();
            btnAgregar = new Button();
            lblAtenciones = new Label();
            lblProductos = new Label();
            grillaProductos = new DataGridView();
            cmbPagos = new ComboBox();
            lblPago = new Label();
            txtNroTarjeta = new TextBox();
            lblNroTarjeta = new Label();
            lblCVV = new Label();
            txtCVV = new TextBox();
            numericUpDown1 = new NumericUpDown();
            btnEliminar = new Button();
            btnGeneraFactura = new Button();
            dateTimePicker1 = new DateTimePicker();
            lblVencimiento = new Label();
            ((System.ComponentModel.ISupportInitialize)grillaAtenciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductosAtencion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // grillaAtenciones
            // 
            grillaAtenciones.AllowUserToAddRows = false;
            grillaAtenciones.AllowUserToDeleteRows = false;
            grillaAtenciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaAtenciones.Location = new Point(12, 34);
            grillaAtenciones.MultiSelect = false;
            grillaAtenciones.Name = "grillaAtenciones";
            grillaAtenciones.ReadOnly = true;
            grillaAtenciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaAtenciones.Size = new Size(423, 285);
            grillaAtenciones.TabIndex = 0;
            grillaAtenciones.CellMouseClick += grillaAtenciones_CellMouseClick;
            // 
            // btnCobrar
            // 
            btnCobrar.Location = new Point(10, 325);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(75, 23);
            btnCobrar.TabIndex = 1;
            btnCobrar.Text = "button1";
            btnCobrar.UseVisualStyleBackColor = true;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // grillaProductosAtencion
            // 
            grillaProductosAtencion.AllowUserToAddRows = false;
            grillaProductosAtencion.AllowUserToDeleteRows = false;
            grillaProductosAtencion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProductosAtencion.Location = new Point(505, 34);
            grillaProductosAtencion.MultiSelect = false;
            grillaProductosAtencion.Name = "grillaProductosAtencion";
            grillaProductosAtencion.ReadOnly = true;
            grillaProductosAtencion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProductosAtencion.Size = new Size(333, 285);
            grillaProductosAtencion.TabIndex = 2;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(505, 448);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "button1";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblAtenciones
            // 
            lblAtenciones.AutoSize = true;
            lblAtenciones.Font = new Font("Segoe UI", 15F);
            lblAtenciones.Location = new Point(12, 3);
            lblAtenciones.Name = "lblAtenciones";
            lblAtenciones.Size = new Size(65, 28);
            lblAtenciones.TabIndex = 4;
            lblAtenciones.Text = "label1";
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Segoe UI", 15F);
            lblProductos.Location = new Point(505, 3);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(65, 28);
            lblProductos.TabIndex = 5;
            lblProductos.Text = "label1";
            // 
            // grillaProductos
            // 
            grillaProductos.AllowUserToAddRows = false;
            grillaProductos.AllowUserToDeleteRows = false;
            grillaProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProductos.Location = new Point(12, 374);
            grillaProductos.MultiSelect = false;
            grillaProductos.Name = "grillaProductos";
            grillaProductos.ReadOnly = true;
            grillaProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProductos.Size = new Size(333, 285);
            grillaProductos.TabIndex = 6;
            // 
            // cmbPagos
            // 
            cmbPagos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPagos.FormattingEnabled = true;
            cmbPagos.Items.AddRange(new object[] { "Efectivo", "Tarjeta débito" });
            cmbPagos.Location = new Point(895, 103);
            cmbPagos.Name = "cmbPagos";
            cmbPagos.Size = new Size(121, 23);
            cmbPagos.TabIndex = 7;
            // 
            // lblPago
            // 
            lblPago.AutoSize = true;
            lblPago.Location = new Point(870, 85);
            lblPago.Name = "lblPago";
            lblPago.Size = new Size(38, 15);
            lblPago.TabIndex = 8;
            lblPago.Text = "label1";
            // 
            // txtNroTarjeta
            // 
            txtNroTarjeta.Location = new Point(895, 171);
            txtNroTarjeta.Name = "txtNroTarjeta";
            txtNroTarjeta.Size = new Size(121, 23);
            txtNroTarjeta.TabIndex = 9;
            // 
            // lblNroTarjeta
            // 
            lblNroTarjeta.AutoSize = true;
            lblNroTarjeta.Location = new Point(870, 153);
            lblNroTarjeta.Name = "lblNroTarjeta";
            lblNroTarjeta.Size = new Size(38, 15);
            lblNroTarjeta.TabIndex = 10;
            lblNroTarjeta.Text = "label1";
            // 
            // lblCVV
            // 
            lblCVV.AutoSize = true;
            lblCVV.Location = new Point(1056, 153);
            lblCVV.Name = "lblCVV";
            lblCVV.Size = new Size(32, 15);
            lblCVV.TabIndex = 11;
            lblCVV.Text = "CVV:";
            // 
            // txtCVV
            // 
            txtCVV.Location = new Point(1072, 171);
            txtCVV.Name = "txtCVV";
            txtCVV.Size = new Size(59, 23);
            txtCVV.TabIndex = 12;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(505, 401);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(75, 23);
            numericUpDown1.TabIndex = 13;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(763, 335);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "button1";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGeneraFactura
            // 
            btnGeneraFactura.Location = new Point(870, 50);
            btnGeneraFactura.Name = "btnGeneraFactura";
            btnGeneraFactura.Size = new Size(75, 23);
            btnGeneraFactura.TabIndex = 16;
            btnGeneraFactura.Text = "button1";
            btnGeneraFactura.UseVisualStyleBackColor = true;
            btnGeneraFactura.Click += btnGenerarFactura_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(895, 237);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(122, 23);
            dateTimePicker1.TabIndex = 17;
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Location = new Point(870, 219);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(38, 15);
            lblVencimiento.TabIndex = 18;
            lblVencimiento.Text = "label1";
            // 
            // FormCobro_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1152, 672);
            Controls.Add(lblVencimiento);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnGeneraFactura);
            Controls.Add(btnEliminar);
            Controls.Add(numericUpDown1);
            Controls.Add(txtCVV);
            Controls.Add(lblCVV);
            Controls.Add(lblNroTarjeta);
            Controls.Add(txtNroTarjeta);
            Controls.Add(lblPago);
            Controls.Add(cmbPagos);
            Controls.Add(grillaProductos);
            Controls.Add(lblProductos);
            Controls.Add(lblAtenciones);
            Controls.Add(btnAgregar);
            Controls.Add(grillaProductosAtencion);
            Controls.Add(btnCobrar);
            Controls.Add(grillaAtenciones);
            Name = "FormCobro_516MF";
            Text = "FormCobro_516MF";
            FormClosed += FormCobro_516MF_FormClosed;
            Load += FormCobro_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaAtenciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductosAtencion).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaAtenciones;
        private Button btnCobrar;
        private DataGridView grillaProductosAtencion;
        private Button btnAgregar;
        private Label lblAtenciones;
        private Label lblProductos;
        private DataGridView grillaProductos;
        private ComboBox cmbPagos;
        private Label lblPago;
        private TextBox txtNroTarjeta;
        private Label lblNroTarjeta;
        private Label lblCVV;
        private TextBox txtCVV;
        private NumericUpDown numericUpDown1;
        private Button btnEliminar;
        private Button btnGeneraFactura;
        private DateTimePicker dateTimePicker1;
        private Label lblVencimiento;
    }
}