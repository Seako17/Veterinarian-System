namespace GUI_516MF.RFN2
{
    partial class FormPago_516MF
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
            grillaOrden = new DataGridView();
            lblVencimiento = new Label();
            dateTimePicker1 = new DateTimePicker();
            btnPagar = new Button();
            txtCVV = new TextBox();
            lblCVV = new Label();
            lblNroTarjeta = new Label();
            txtNroTarjeta = new TextBox();
            ((System.ComponentModel.ISupportInitialize)grillaOrden).BeginInit();
            SuspendLayout();
            // 
            // grillaOrden
            // 
            grillaOrden.AllowUserToAddRows = false;
            grillaOrden.AllowUserToDeleteRows = false;
            grillaOrden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaOrden.Location = new Point(23, 30);
            grillaOrden.MultiSelect = false;
            grillaOrden.Name = "grillaOrden";
            grillaOrden.ReadOnly = true;
            grillaOrden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaOrden.Size = new Size(409, 285);
            grillaOrden.TabIndex = 0;
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Location = new Point(438, 150);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(38, 15);
            lblVencimiento.TabIndex = 27;
            lblVencimiento.Text = "label1";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(463, 168);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(122, 23);
            dateTimePicker1.TabIndex = 26;
            // 
            // btnPagar
            // 
            btnPagar.Location = new Point(440, 39);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(75, 23);
            btnPagar.TabIndex = 25;
            btnPagar.Text = "button1";
            btnPagar.UseVisualStyleBackColor = true;
            btnPagar.Click += btnPagar_Click;
            // 
            // txtCVV
            // 
            txtCVV.Location = new Point(640, 102);
            txtCVV.Name = "txtCVV";
            txtCVV.Size = new Size(59, 23);
            txtCVV.TabIndex = 24;
            // 
            // lblCVV
            // 
            lblCVV.AutoSize = true;
            lblCVV.Location = new Point(624, 84);
            lblCVV.Name = "lblCVV";
            lblCVV.Size = new Size(32, 15);
            lblCVV.TabIndex = 23;
            lblCVV.Text = "CVV:";
            // 
            // lblNroTarjeta
            // 
            lblNroTarjeta.AutoSize = true;
            lblNroTarjeta.Location = new Point(438, 84);
            lblNroTarjeta.Name = "lblNroTarjeta";
            lblNroTarjeta.Size = new Size(38, 15);
            lblNroTarjeta.TabIndex = 22;
            lblNroTarjeta.Text = "label1";
            // 
            // txtNroTarjeta
            // 
            txtNroTarjeta.Location = new Point(463, 102);
            txtNroTarjeta.Name = "txtNroTarjeta";
            txtNroTarjeta.Size = new Size(121, 23);
            txtNroTarjeta.TabIndex = 21;
            // 
            // FormPago_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1179, 628);
            Controls.Add(lblVencimiento);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnPagar);
            Controls.Add(txtCVV);
            Controls.Add(lblCVV);
            Controls.Add(lblNroTarjeta);
            Controls.Add(txtNroTarjeta);
            Controls.Add(grillaOrden);
            Name = "FormPago_516MF";
            Text = "FormPago_516MF";
            Load += FormPago_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaOrden).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView grillaOrden;
        private Label lblVencimiento;
        private DateTimePicker dateTimePicker1;
        private Button btnPagar;
        private TextBox txtCVV;
        private Label lblCVV;
        private Label lblNroTarjeta;
        private TextBox txtNroTarjeta;
    }
}