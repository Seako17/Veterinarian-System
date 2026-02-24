namespace GUI_516MF.RFN2
{
    partial class FormRecepcion_516MF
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
            grillaPedidos = new DataGridView();
            btnRecibir = new Button();
            ((System.ComponentModel.ISupportInitialize)grillaPedidos).BeginInit();
            SuspendLayout();
            // 
            // grillaPedidos
            // 
            grillaPedidos.AllowUserToAddRows = false;
            grillaPedidos.AllowUserToDeleteRows = false;
            grillaPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaPedidos.Location = new Point(22, 33);
            grillaPedidos.MultiSelect = false;
            grillaPedidos.Name = "grillaPedidos";
            grillaPedidos.ReadOnly = true;
            grillaPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaPedidos.Size = new Size(434, 245);
            grillaPedidos.TabIndex = 0;
            // 
            // btnRecibir
            // 
            btnRecibir.Location = new Point(462, 80);
            btnRecibir.Name = "btnRecibir";
            btnRecibir.Size = new Size(75, 23);
            btnRecibir.TabIndex = 1;
            btnRecibir.Text = "button1";
            btnRecibir.UseVisualStyleBackColor = true;
            btnRecibir.Click += btnRecibir_Click;
            // 
            // FormRecepcion_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1185, 631);
            Controls.Add(btnRecibir);
            Controls.Add(grillaPedidos);
            Name = "FormRecepcion_516MF";
            Text = "FormRecepcion_516MF";
            Load += FormRecepcion_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaPedidos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView grillaPedidos;
        private Button btnRecibir;
    }
}