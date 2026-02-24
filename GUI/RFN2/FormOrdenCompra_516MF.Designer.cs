namespace GUI_516MF.RFN2
{
    partial class FormOrdenCompra_516MF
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
            grillaSolicitud = new DataGridView();
            btnAceptar = new Button();
            btnCancelar = new Button();
            btnGenerar = new Button();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            numeric = new NumericUpDown();
            lblCantidad = new Label();
            grillaPedido = new DataGridView();
            btnEliminar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)grillaSolicitud).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grillaPedido).BeginInit();
            SuspendLayout();
            // 
            // grillaSolicitud
            // 
            grillaSolicitud.AllowUserToAddRows = false;
            grillaSolicitud.AllowUserToDeleteRows = false;
            grillaSolicitud.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaSolicitud.Location = new Point(12, 36);
            grillaSolicitud.MultiSelect = false;
            grillaSolicitud.Name = "grillaSolicitud";
            grillaSolicitud.ReadOnly = true;
            grillaSolicitud.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaSolicitud.Size = new Size(433, 310);
            grillaSolicitud.TabIndex = 0;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(268, 352);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "button1";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAgregar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(370, 352);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "button2";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(992, 68);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(75, 23);
            btnGenerar.TabIndex = 3;
            btnGenerar.Text = "button3";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(27, 361);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(43, 15);
            lblPrecio.TabIndex = 12;
            lblPrecio.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(76, 353);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 11;
            // 
            // numeric
            // 
            numeric.Location = new Point(76, 382);
            numeric.Name = "numeric";
            numeric.Size = new Size(100, 23);
            numeric.TabIndex = 14;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(12, 390);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 13;
            lblCantidad.Text = "Cantidad:";
            // 
            // grillaPedido
            // 
            grillaPedido.AllowUserToAddRows = false;
            grillaPedido.AllowUserToDeleteRows = false;
            grillaPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaPedido.Location = new Point(544, 36);
            grillaPedido.MultiSelect = false;
            grillaPedido.Name = "grillaPedido";
            grillaPedido.ReadOnly = true;
            grillaPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaPedido.Size = new Size(442, 310);
            grillaPedido.TabIndex = 15;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(992, 114);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "button1";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(566, 9);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 17;
            label1.Text = "label1";
            // 
            // FormOrdenCompra_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1174, 569);
            Controls.Add(label1);
            Controls.Add(btnEliminar);
            Controls.Add(grillaPedido);
            Controls.Add(numeric);
            Controls.Add(lblCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(btnGenerar);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(grillaSolicitud);
            Name = "FormOrdenCompra_516MF";
            Text = "FormOrdenCompra_516MF";
            FormClosed += FormOrdenCompra_516MF_FormClosed;
            Load += FormOrdenCompra_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaSolicitud).EndInit();
            ((System.ComponentModel.ISupportInitialize)numeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)grillaPedido).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaSolicitud;
        private Button btnAceptar;
        private Button btnCancelar;
        private Button btnGenerar;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private NumericUpDown numeric;
        private Label lblCantidad;
        private DataGridView grillaPedido;
        private Button btnEliminar;
        private Label label1;
    }
}