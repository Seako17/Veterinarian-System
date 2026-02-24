namespace GUI_516MF
{
    partial class FormPerfiles_516MF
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
            listBox1 = new ListBox();
            lblPermisos = new Label();
            btnCrearFamilia = new Button();
            txtNomFam = new TextBox();
            lblNomFam = new Label();
            treeViewFamilia = new TreeView();
            treeViewPerfil = new TreeView();
            lblNomPerfil = new Label();
            txtNomPerfil = new TextBox();
            btnCrearPerfil = new Button();
            AsignaAFamilia = new Button();
            AsigaAPerfil = new Button();
            btnSelect = new Button();
            btnElimFamilia = new Button();
            btnElimDePerfil = new Button();
            lblFamilia = new Label();
            lblPerfil = new Label();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(28, 64);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(231, 214);
            listBox1.TabIndex = 0;
            listBox1.MouseClick += listBox1_MouseClick;
            // 
            // lblPermisos
            // 
            lblPermisos.AutoSize = true;
            lblPermisos.Font = new Font("Segoe UI", 15F);
            lblPermisos.Location = new Point(28, 24);
            lblPermisos.Name = "lblPermisos";
            lblPermisos.Size = new Size(89, 28);
            lblPermisos.TabIndex = 1;
            lblPermisos.Text = "Permisos";
            // 
            // btnCrearFamilia
            // 
            btnCrearFamilia.Location = new Point(355, 284);
            btnCrearFamilia.Name = "btnCrearFamilia";
            btnCrearFamilia.Size = new Size(85, 23);
            btnCrearFamilia.TabIndex = 2;
            btnCrearFamilia.Text = "Crear familia";
            btnCrearFamilia.UseVisualStyleBackColor = true;
            btnCrearFamilia.Click += btnCrearFamilia_Click;
            // 
            // txtNomFam
            // 
            txtNomFam.Location = new Point(416, 321);
            txtNomFam.Name = "txtNomFam";
            txtNomFam.Size = new Size(100, 23);
            txtNomFam.TabIndex = 3;
            // 
            // lblNomFam
            // 
            lblNomFam.AutoSize = true;
            lblNomFam.Location = new Point(356, 324);
            lblNomFam.Name = "lblNomFam";
            lblNomFam.Size = new Size(54, 15);
            lblNomFam.TabIndex = 4;
            lblNomFam.Text = "Nombre:";
            // 
            // treeViewFamilia
            // 
            treeViewFamilia.Location = new Point(355, 64);
            treeViewFamilia.Name = "treeViewFamilia";
            treeViewFamilia.Size = new Size(213, 214);
            treeViewFamilia.TabIndex = 5;
            // 
            // treeViewPerfil
            // 
            treeViewPerfil.Location = new Point(776, 64);
            treeViewPerfil.Name = "treeViewPerfil";
            treeViewPerfil.Size = new Size(213, 214);
            treeViewPerfil.TabIndex = 9;
            // 
            // lblNomPerfil
            // 
            lblNomPerfil.AutoSize = true;
            lblNomPerfil.Location = new Point(778, 327);
            lblNomPerfil.Name = "lblNomPerfil";
            lblNomPerfil.Size = new Size(54, 15);
            lblNomPerfil.TabIndex = 8;
            lblNomPerfil.Text = "Nombre:";
            // 
            // txtNomPerfil
            // 
            txtNomPerfil.Location = new Point(838, 324);
            txtNomPerfil.Name = "txtNomPerfil";
            txtNomPerfil.Size = new Size(100, 23);
            txtNomPerfil.TabIndex = 7;
            // 
            // btnCrearPerfil
            // 
            btnCrearPerfil.Location = new Point(776, 284);
            btnCrearPerfil.Name = "btnCrearPerfil";
            btnCrearPerfil.Size = new Size(85, 23);
            btnCrearPerfil.TabIndex = 6;
            btnCrearPerfil.Text = "Crear perfil";
            btnCrearPerfil.UseVisualStyleBackColor = true;
            btnCrearPerfil.Click += button1_Click;
            // 
            // AsignaAFamilia
            // 
            AsignaAFamilia.Location = new Point(493, 284);
            AsignaAFamilia.Name = "AsignaAFamilia";
            AsignaAFamilia.Size = new Size(75, 23);
            AsignaAFamilia.TabIndex = 10;
            AsignaAFamilia.Text = "Asignar";
            AsignaAFamilia.UseVisualStyleBackColor = true;
            AsignaAFamilia.Click += AsignaAFamilia_Click;
            // 
            // AsigaAPerfil
            // 
            AsigaAPerfil.Location = new Point(914, 284);
            AsigaAPerfil.Name = "AsigaAPerfil";
            AsigaAPerfil.Size = new Size(75, 23);
            AsigaAPerfil.TabIndex = 11;
            AsigaAPerfil.Text = "Asignar";
            AsigaAPerfil.UseVisualStyleBackColor = true;
            AsigaAPerfil.Click += AsigaAPerfil_Click;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(574, 79);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(75, 23);
            btnSelect.TabIndex = 12;
            btnSelect.Text = "Seleccionar";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnElimFamilia
            // 
            btnElimFamilia.Location = new Point(574, 122);
            btnElimFamilia.Name = "btnElimFamilia";
            btnElimFamilia.Size = new Size(75, 23);
            btnElimFamilia.TabIndex = 13;
            btnElimFamilia.Text = "Eliminar";
            btnElimFamilia.UseVisualStyleBackColor = true;
            btnElimFamilia.Click += btnElimFamilia_Click;
            // 
            // btnElimDePerfil
            // 
            btnElimDePerfil.Location = new Point(995, 141);
            btnElimDePerfil.Name = "btnElimDePerfil";
            btnElimDePerfil.Size = new Size(75, 23);
            btnElimDePerfil.TabIndex = 14;
            btnElimDePerfil.Text = "Eliminar";
            btnElimDePerfil.UseVisualStyleBackColor = true;
            btnElimDePerfil.Click += btnElimDePerfil_Click;
            // 
            // lblFamilia
            // 
            lblFamilia.AutoSize = true;
            lblFamilia.Font = new Font("Segoe UI", 15F);
            lblFamilia.Location = new Point(355, 24);
            lblFamilia.Name = "lblFamilia";
            lblFamilia.Size = new Size(81, 28);
            lblFamilia.TabIndex = 15;
            lblFamilia.Text = "Familias";
            // 
            // lblPerfil
            // 
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Segoe UI", 15F);
            lblPerfil.Location = new Point(772, 24);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(73, 28);
            lblPerfil.TabIndex = 16;
            lblPerfil.Text = "Perfiles";
            // 
            // FormPerfiles_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1236, 624);
            Controls.Add(lblPerfil);
            Controls.Add(lblFamilia);
            Controls.Add(btnElimDePerfil);
            Controls.Add(btnElimFamilia);
            Controls.Add(btnSelect);
            Controls.Add(AsigaAPerfil);
            Controls.Add(AsignaAFamilia);
            Controls.Add(treeViewPerfil);
            Controls.Add(lblNomPerfil);
            Controls.Add(txtNomPerfil);
            Controls.Add(btnCrearPerfil);
            Controls.Add(treeViewFamilia);
            Controls.Add(lblNomFam);
            Controls.Add(txtNomFam);
            Controls.Add(btnCrearFamilia);
            Controls.Add(lblPermisos);
            Controls.Add(listBox1);
            Name = "FormPerfiles_516MF";
            Text = "FormPerfiles_516MF";
            FormClosed += FormPerfiles_516MF_FormClosed;
            Load += FormPerfiles_516MF_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Label lblPermisos;
        private Button btnCrearFamilia;
        private TextBox txtNomFam;
        private Label lblNomFam;
        private TreeView treeViewFamilia;
        private TreeView treeViewPerfil;
        private Label lblNomPerfil;
        private TextBox txtNomPerfil;
        private Button btnCrearPerfil;
        private Button AsignaAFamilia;
        private Button AsigaAPerfil;
        private Button btnSelect;
        private Button btnElimFamilia;
        private Button btnElimDePerfil;
        private Label lblFamilia;
        private Label lblPerfil;
    }
}