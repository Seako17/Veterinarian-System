namespace GUI_516MF
{
    partial class FormProducto_516MF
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
            grillaProductos = new DataGridView();
            lbl1 = new Label();
            btnPrecio = new Button();
            listBox1 = new ListBox();
            btnAgregar = new Button();
            txtCod = new TextBox();
            txtNombre = new TextBox();
            cmbBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)grillaProductos).BeginInit();
            SuspendLayout();
            // 
            // grillaProductos
            // 
            grillaProductos.AllowUserToAddRows = false;
            grillaProductos.AllowUserToDeleteRows = false;
            grillaProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProductos.Location = new Point(24, 40);
            grillaProductos.MultiSelect = false;
            grillaProductos.Name = "grillaProductos";
            grillaProductos.ReadOnly = true;
            grillaProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProductos.Size = new Size(444, 285);
            grillaProductos.TabIndex = 0;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 15F);
            lbl1.Location = new Point(24, 9);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(101, 28);
            lbl1.TabIndex = 1;
            lbl1.Text = "Productos";
            // 
            // btnPrecio
            // 
            btnPrecio.Location = new Point(321, 340);
            btnPrecio.Name = "btnPrecio";
            btnPrecio.Size = new Size(147, 23);
            btnPrecio.TabIndex = 15;
            btnPrecio.Text = "button1";
            btnPrecio.UseVisualStyleBackColor = true;
            btnPrecio.Click += btnPrecio_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(694, 40);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(182, 274);
            listBox1.TabIndex = 16;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(891, 70);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "button1";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtCod
            // 
            txtCod.Location = new Point(772, 320);
            txtCod.Name = "txtCod";
            txtCod.Size = new Size(59, 23);
            txtCod.TabIndex = 18;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(772, 369);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 19;
            // 
            // cmbBox
            // 
            cmbBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBox.FormattingEnabled = true;
            cmbBox.Location = new Point(772, 418);
            cmbBox.Name = "cmbBox";
            cmbBox.Size = new Size(100, 23);
            cmbBox.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(682, 323);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 21;
            label1.Text = "Cod Producto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(712, 372);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 22;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(732, 426);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 23;
            label3.Text = "Tipo:";
            // 
            // FormProducto_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1113, 601);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbBox);
            Controls.Add(txtNombre);
            Controls.Add(txtCod);
            Controls.Add(btnAgregar);
            Controls.Add(listBox1);
            Controls.Add(btnPrecio);
            Controls.Add(lbl1);
            Controls.Add(grillaProductos);
            Name = "FormProducto_516MF";
            Text = "FormProducto_516MF";
            FormClosed += FormProducto_516MF_FormClosed;
            Load += FormProducto_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaProductos;
        private Label lbl1;
        private Button btnPrecio;
        private ListBox listBox1;
        private Button btnAgregar;
        private TextBox txtCod;
        private TextBox txtNombre;
        private ComboBox cmbBox;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}