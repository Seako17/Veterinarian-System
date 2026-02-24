namespace GUI_516MF.ServicioUsuario
{
    partial class FormRecuperar_516MF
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
            label1 = new Label();
            btnRecalcula = new Button();
            btnRestore = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(318, 27);
            label1.Name = "label1";
            label1.Size = new Size(266, 31);
            label1.TabIndex = 0;
            label1.Text = "Inconsistencia de Datos";
            // 
            // btnRecalcula
            // 
            btnRecalcula.Font = new Font("Segoe UI", 15F);
            btnRecalcula.Location = new Point(335, 107);
            btnRecalcula.Name = "btnRecalcula";
            btnRecalcula.Size = new Size(219, 76);
            btnRecalcula.TabIndex = 1;
            btnRecalcula.Text = "button1";
            btnRecalcula.UseVisualStyleBackColor = true;
            btnRecalcula.Click += btnRecalcula_Click;
            // 
            // btnRestore
            // 
            btnRestore.Font = new Font("Segoe UI", 15F);
            btnRestore.Location = new Point(335, 226);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(219, 76);
            btnRestore.TabIndex = 2;
            btnRestore.Text = "button2";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 15F);
            btnSalir.Location = new Point(335, 345);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(219, 76);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "button3";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormRecuperar_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1017, 566);
            Controls.Add(btnSalir);
            Controls.Add(btnRestore);
            Controls.Add(btnRecalcula);
            Controls.Add(label1);
            Name = "FormRecuperar_516MF";
            Text = "FormRecuperar_516MF";
            Load += FormRecuperar_516MF_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnRecalcula;
        private Button btnRestore;
        private Button btnSalir;
    }
}