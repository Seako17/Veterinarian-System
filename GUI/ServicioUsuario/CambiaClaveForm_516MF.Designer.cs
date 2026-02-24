namespace GUI
{
    partial class CambiaClaveForm_516MF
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
            txtPass = new TextBox();
            txtNva = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cambiaBTN = new Button();
            cancelaBTN = new Button();
            checkBox1 = new CheckBox();
            label3 = new Label();
            txtConfirm = new TextBox();
            SuspendLayout();
            // 
            // txtPass
            // 
            txtPass.Location = new Point(355, 38);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(149, 23);
            txtPass.TabIndex = 0;
            // 
            // txtNva
            // 
            txtNva.Location = new Point(355, 106);
            txtNva.Name = "txtNva";
            txtNva.PasswordChar = '*';
            txtNva.Size = new Size(149, 23);
            txtNva.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(311, 20);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 3;
            label1.Text = "Contraseña actual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(311, 88);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 4;
            label2.Text = "Nueva contraseña:";
            // 
            // cambiaBTN
            // 
            cambiaBTN.Location = new Point(341, 215);
            cambiaBTN.Name = "cambiaBTN";
            cambiaBTN.Size = new Size(75, 23);
            cambiaBTN.TabIndex = 5;
            cambiaBTN.Text = "Cambiar";
            cambiaBTN.UseVisualStyleBackColor = true;
            cambiaBTN.Click += cambiaBTN_Click;
            // 
            // cancelaBTN
            // 
            cancelaBTN.Location = new Point(448, 215);
            cancelaBTN.Name = "cancelaBTN";
            cancelaBTN.Size = new Size(75, 23);
            cancelaBTN.TabIndex = 6;
            cancelaBTN.Text = "Cancelar";
            cancelaBTN.UseVisualStyleBackColor = true;
            cancelaBTN.Click += cancelaBTN_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(524, 40);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(67, 19);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "Mostrar";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(311, 154);
            label3.Name = "label3";
            label3.Size = new Size(125, 15);
            label3.TabIndex = 9;
            label3.Text = "Confirmar contraseña:";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(355, 172);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(149, 23);
            txtConfirm.TabIndex = 8;
            // 
            // CambiaClaveForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1121, 530);
            Controls.Add(label3);
            Controls.Add(txtConfirm);
            Controls.Add(checkBox1);
            Controls.Add(cancelaBTN);
            Controls.Add(cambiaBTN);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNva);
            Controls.Add(txtPass);
            Name = "CambiaClaveForm";
            Text = "CambiaClaveForm";
            Load += CambiaClaveForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPass;
        private TextBox txtNva;
        private Label label1;
        private Label label2;
        private Button cambiaBTN;
        private Button cancelaBTN;
        private CheckBox checkBox1;
        private Label label3;
        private TextBox txtConfirm;
    }
}