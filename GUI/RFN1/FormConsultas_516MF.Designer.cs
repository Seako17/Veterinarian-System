namespace GUI_516MF
{
    partial class FormConsultas_516MF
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
            btnConsultaCrear = new Button();
            btnAceptar = new Button();
            btnCancelar = new Button();
            grillaClientes = new DataGridView();
            grillaMascotas = new DataGridView();
            lblClientes = new Label();
            lblMascotas = new Label();
            lblMotivo = new Label();
            cmbBoxMotivos = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)grillaClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaMascotas).BeginInit();
            SuspendLayout();
            // 
            // btnConsultaCrear
            // 
            btnConsultaCrear.Location = new Point(13, 347);
            btnConsultaCrear.Name = "btnConsultaCrear";
            btnConsultaCrear.Size = new Size(111, 35);
            btnConsultaCrear.TabIndex = 0;
            btnConsultaCrear.Text = "Generar Consulta";
            btnConsultaCrear.UseVisualStyleBackColor = true;
            btnConsultaCrear.Click += btnConsultaCrear_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(13, 402);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(111, 35);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(13, 457);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(111, 35);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // grillaClientes
            // 
            grillaClientes.AllowUserToAddRows = false;
            grillaClientes.AllowUserToDeleteRows = false;
            grillaClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaClientes.Location = new Point(14, 44);
            grillaClientes.Name = "grillaClientes";
            grillaClientes.ReadOnly = true;
            grillaClientes.Size = new Size(476, 285);
            grillaClientes.TabIndex = 3;
            grillaClientes.CellMouseClick += grillaClientes_CellMouseClick;
            // 
            // grillaMascotas
            // 
            grillaMascotas.AllowUserToAddRows = false;
            grillaMascotas.AllowUserToDeleteRows = false;
            grillaMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaMascotas.Location = new Point(657, 44);
            grillaMascotas.Name = "grillaMascotas";
            grillaMascotas.ReadOnly = true;
            grillaMascotas.Size = new Size(476, 285);
            grillaMascotas.TabIndex = 4;
            // 
            // lblClientes
            // 
            lblClientes.AutoSize = true;
            lblClientes.Font = new Font("Segoe UI", 15F);
            lblClientes.Location = new Point(8, 13);
            lblClientes.Name = "lblClientes";
            lblClientes.Size = new Size(80, 28);
            lblClientes.TabIndex = 5;
            lblClientes.Text = "Clientes";
            // 
            // lblMascotas
            // 
            lblMascotas.AutoSize = true;
            lblMascotas.Font = new Font("Segoe UI", 15F);
            lblMascotas.Location = new Point(657, 13);
            lblMascotas.Name = "lblMascotas";
            lblMascotas.Size = new Size(198, 28);
            lblMascotas.TabIndex = 6;
            lblMascotas.Text = "Mascotas de [Cliente]";
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(227, 348);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 37;
            lblMotivo.Text = "Motivo:";
            // 
            // cmbBoxMotivos
            // 
            cmbBoxMotivos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBoxMotivos.FormattingEnabled = true;
            cmbBoxMotivos.Items.AddRange(new object[] { "Vacunación", "Control general", "Desparasitación", "Síntomas extaños", "Castración" });
            cmbBoxMotivos.Location = new Point(281, 345);
            cmbBoxMotivos.Name = "cmbBoxMotivos";
            cmbBoxMotivos.Size = new Size(121, 23);
            cmbBoxMotivos.TabIndex = 38;
            // 
            // FormConsultas_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1337, 687);
            Controls.Add(cmbBoxMotivos);
            Controls.Add(lblMotivo);
            Controls.Add(lblMascotas);
            Controls.Add(lblClientes);
            Controls.Add(grillaMascotas);
            Controls.Add(grillaClientes);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(btnConsultaCrear);
            Name = "FormConsultas_516MF";
            Text = "FormConsultas_516MF";
            Load += FormConsultas_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaMascotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConsultaCrear;
        private Button btnAceptar;
        private Button btnCancelar;
        private DataGridView grillaClientes;
        private DataGridView grillaMascotas;
        private Label lblClientes;
        private Label lblMascotas;
        private Label lblMotivo;
        private ComboBox cmbBoxMotivos;
    }
}