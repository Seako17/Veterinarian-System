namespace GUI_516MF
{
    partial class FormFacturas_516MF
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
            grillaFacturas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grillaFacturas).BeginInit();
            SuspendLayout();
            // 
            // grillaFacturas
            // 
            grillaFacturas.AllowUserToAddRows = false;
            grillaFacturas.AllowUserToDeleteRows = false;
            grillaFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grillaFacturas.Location = new Point(72, 28);
            grillaFacturas.MultiSelect = false;
            grillaFacturas.Name = "grillaFacturas";
            grillaFacturas.ReadOnly = true;
            grillaFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaFacturas.Size = new Size(278, 255);
            grillaFacturas.TabIndex = 0;
            grillaFacturas.CellMouseDoubleClick += grillaFacturas_CellMouseDoubleClick;
            // 
            // FormFacturas_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(grillaFacturas);
            Name = "FormFacturas_516MF";
            Text = "FormFacturas_516MF";
            FormClosed += FormFacturas_516MF_FormClosed;
            Load += FormFacturas_516MF_Load;
            ((System.ComponentModel.ISupportInitialize)grillaFacturas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView grillaFacturas;
    }
}