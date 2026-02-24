namespace GUI_516MF
{
    partial class FormAtenciones_516MF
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
            grillaConsultas = new DataGridView();
            label1 = new Label();
            btnAtender = new Button();
            txtDiag = new TextBox();
            lblDiag = new Label();
            lblObs = new Label();
            txtObservaciones = new TextBox();
            grillaProductos = new DataGridView();
            label5 = new Label();
            btnAgregar = new Button();
            numericUpDown1 = new NumericUpDown();
            lblCantidad = new Label();
            btnGuardar = new Button();
            ((System.ComponentModel.ISupportInitialize)grillaConsultas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // grillaConsultas
            // 
            grillaConsultas.AllowUserToAddRows = false;
            grillaConsultas.AllowUserToDeleteRows = false;
            grillaConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaConsultas.Location = new Point(29, 40);
            grillaConsultas.MultiSelect = false;
            grillaConsultas.Name = "grillaConsultas";
            grillaConsultas.ReadOnly = true;
            grillaConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaConsultas.Size = new Size(400, 285);
            grillaConsultas.TabIndex = 0;
            grillaConsultas.CellMouseClick += grillaConsultas_CellMouseClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(29, 9);
            label1.Name = "label1";
            label1.Size = new Size(96, 28);
            label1.TabIndex = 1;
            label1.Text = "Consultas";
            // 
            // btnAtender
            // 
            btnAtender.Location = new Point(29, 342);
            btnAtender.Name = "btnAtender";
            btnAtender.Size = new Size(105, 28);
            btnAtender.TabIndex = 2;
            btnAtender.Text = "Atender";
            btnAtender.UseVisualStyleBackColor = true;
            btnAtender.Click += btnAtender_Click;
            // 
            // txtDiag
            // 
            txtDiag.Location = new Point(106, 389);
            txtDiag.Multiline = true;
            txtDiag.Name = "txtDiag";
            txtDiag.Size = new Size(240, 58);
            txtDiag.TabIndex = 3;
            // 
            // lblDiag
            // 
            lblDiag.AutoSize = true;
            lblDiag.Font = new Font("Segoe UI", 9F);
            lblDiag.Location = new Point(27, 392);
            lblDiag.Name = "lblDiag";
            lblDiag.Size = new Size(73, 15);
            lblDiag.TabIndex = 4;
            lblDiag.Text = "Diagnóstico:";
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Font = new Font("Segoe UI", 9F);
            lblObs.Location = new Point(372, 395);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(87, 15);
            lblObs.TabIndex = 8;
            lblObs.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(465, 389);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(243, 58);
            txtObservaciones.TabIndex = 7;
            // 
            // grillaProductos
            // 
            grillaProductos.AllowUserToAddRows = false;
            grillaProductos.AllowUserToDeleteRows = false;
            grillaProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProductos.Location = new Point(496, 40);
            grillaProductos.MultiSelect = false;
            grillaProductos.Name = "grillaProductos";
            grillaProductos.ReadOnly = true;
            grillaProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProductos.Size = new Size(332, 285);
            grillaProductos.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(496, 9);
            label5.Name = "label5";
            label5.Size = new Size(101, 28);
            label5.TabIndex = 10;
            label5.Text = "Productos";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(950, 103);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "button1";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(1012, 61);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(55, 23);
            numericUpDown1.TabIndex = 12;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(950, 63);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(38, 15);
            lblCantidad.TabIndex = 13;
            lblCantidad.Text = "label6";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(950, 287);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "button1";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FormAtenciones_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1094, 608);
            Controls.Add(btnGuardar);
            Controls.Add(lblCantidad);
            Controls.Add(numericUpDown1);
            Controls.Add(btnAgregar);
            Controls.Add(label5);
            Controls.Add(grillaProductos);
            Controls.Add(lblObs);
            Controls.Add(txtObservaciones);
            Controls.Add(lblDiag);
            Controls.Add(txtDiag);
            Controls.Add(btnAtender);
            Controls.Add(label1);
            Controls.Add(grillaConsultas);
            Name = "FormAtenciones_516MF";
            Text = "FormAtenciones_516MF";
            FormClosed += FormAtenciones_516MF_FormClosed;
            Load += FormAtenciones_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaConsultas).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaConsultas;
        private Label label1;
        private Button btnAtender;
        private TextBox txtDiag;
        private Label lblDiag;
        private Label lblTra;
        private TextBox txtTratam;
        private Label lblObs;
        private TextBox txtObservaciones;
        private DataGridView grillaProductos;
        private Label label5;
        private Button btnAgregar;
        private NumericUpDown numericUpDown1;
        private Label lblCantidad;
        private Button btnGuardar;
    }
}