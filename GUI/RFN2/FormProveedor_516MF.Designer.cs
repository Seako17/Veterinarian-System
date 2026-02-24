namespace GUI_516MF.RFN2
{
    partial class FormProveedor_516MF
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
            grillaProveedor = new DataGridView();
            btnAdd = new Button();
            btnElim = new Button();
            btnSerial = new Button();
            btnDeserial = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCUIT = new TextBox();
            txtRznSoc = new TextBox();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            btnActualiza = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            listBox1 = new ListBox();
            ((System.ComponentModel.ISupportInitialize)grillaProveedor).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // grillaProveedor
            // 
            grillaProveedor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaProveedor.Location = new Point(41, 34);
            grillaProveedor.MultiSelect = false;
            grillaProveedor.Name = "grillaProveedor";
            grillaProveedor.ReadOnly = true;
            grillaProveedor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaProveedor.Size = new Size(560, 285);
            grillaProveedor.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(342, 334);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Agregar";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnElim
            // 
            btnElim.Location = new Point(480, 334);
            btnElim.Name = "btnElim";
            btnElim.Size = new Size(75, 23);
            btnElim.TabIndex = 3;
            btnElim.Text = "Eliminar";
            btnElim.UseVisualStyleBackColor = true;
            btnElim.Click += btnElim_Click;
            // 
            // btnSerial
            // 
            btnSerial.Location = new Point(622, 34);
            btnSerial.Name = "btnSerial";
            btnSerial.Size = new Size(81, 23);
            btnSerial.TabIndex = 4;
            btnSerial.Text = "Serializar";
            btnSerial.UseVisualStyleBackColor = true;
            btnSerial.Click += btnSerial_Click;
            // 
            // btnDeserial
            // 
            btnDeserial.Location = new Point(622, 75);
            btnDeserial.Name = "btnDeserial";
            btnDeserial.Size = new Size(81, 23);
            btnDeserial.TabIndex = 5;
            btnDeserial.Text = "Deserializar";
            btnDeserial.UseVisualStyleBackColor = true;
            btnDeserial.Click += btnDeserial_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 6;
            label1.Text = "CUIT:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 33);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 7;
            label2.Text = "Razón social:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 69);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 8;
            label3.Text = "Teléfono:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 99);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 9;
            label4.Text = "Email:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCUIT
            // 
            txtCUIT.Location = new Point(85, 3);
            txtCUIT.Name = "txtCUIT";
            txtCUIT.Size = new Size(100, 23);
            txtCUIT.TabIndex = 10;
            txtCUIT.Enter += textBox1_Enter;
            txtCUIT.Leave += textBox1_Leave;
            // 
            // txtRznSoc
            // 
            txtRznSoc.Location = new Point(85, 36);
            txtRznSoc.Name = "txtRznSoc";
            txtRznSoc.Size = new Size(100, 23);
            txtRznSoc.TabIndex = 11;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(85, 72);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(100, 23);
            txtTel.TabIndex = 12;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(85, 102);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 13;
            // 
            // btnActualiza
            // 
            btnActualiza.Location = new Point(622, 157);
            btnActualiza.Name = "btnActualiza";
            btnActualiza.Size = new Size(81, 23);
            btnActualiza.TabIndex = 15;
            btnActualiza.Text = "Reestablecer";
            btnActualiza.UseVisualStyleBackColor = true;
            btnActualiza.Click += btnActualiza_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.6569347F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69.34306F));
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(txtEmail, 1, 3);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(txtTel, 1, 2);
            tableLayoutPanel1.Controls.Add(txtCUIT, 1, 0);
            tableLayoutPanel1.Controls.Add(txtRznSoc, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Location = new Point(30, 363);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.Size = new Size(268, 128);
            tableLayoutPanel1.TabIndex = 16;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(821, 376);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(214, 244);
            listBox1.TabIndex = 17;
            // 
            // FormProveedor_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1130, 651);
            Controls.Add(listBox1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnActualiza);
            Controls.Add(btnDeserial);
            Controls.Add(btnSerial);
            Controls.Add(btnElim);
            Controls.Add(btnAdd);
            Controls.Add(grillaProveedor);
            Name = "FormProveedor_516MF";
            Text = "FormProveedores_516MF";
            Load += FormProveedor_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaProveedor).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView grillaProveedor;
        private Button btnAdd;
        private Button btnElim;
        private Button btnSerial;
        private Button btnDeserial;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCUIT;
        private TextBox txtRznSoc;
        private TextBox txtTel;
        private TextBox txtEmail;
        private Button btnActualiza;
        private TableLayoutPanel tableLayoutPanel1;
        private ListBox listBox1;
    }
}