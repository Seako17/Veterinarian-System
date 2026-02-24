namespace GUI_516MF.ServicioUsuario
{
    partial class Dashboard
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
            btnAño = new Button();
            btnIntervalo = new Button();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            Inicio = new Label();
            Fin = new Label();
            btnAbrir = new Button();
            SuspendLayout();
            // 
            // btnAño
            // 
            btnAño.Location = new Point(455, 76);
            btnAño.Name = "btnAño";
            btnAño.Size = new Size(75, 23);
            btnAño.TabIndex = 0;
            btnAño.Text = "Anual";
            btnAño.UseVisualStyleBackColor = true;
            btnAño.Click += btnAño_Click;
            // 
            // btnIntervalo
            // 
            btnIntervalo.Location = new Point(455, 132);
            btnIntervalo.Name = "btnIntervalo";
            btnIntervalo.Size = new Size(75, 23);
            btnIntervalo.TabIndex = 1;
            btnIntervalo.Text = "Intervalo Mes";
            btnIntervalo.UseVisualStyleBackColor = true;
            btnIntervalo.Click += btnIntervalo_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(139, 74);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 2;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(139, 133);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 3;
            // 
            // Inicio
            // 
            Inicio.AutoSize = true;
            Inicio.Location = new Point(63, 80);
            Inicio.Name = "Inicio";
            Inicio.Size = new Size(70, 15);
            Inicio.TabIndex = 4;
            Inicio.Text = "Fecha inicio";
            // 
            // Fin
            // 
            Fin.AutoSize = true;
            Fin.Location = new Point(78, 139);
            Fin.Name = "Fin";
            Fin.Size = new Size(55, 15);
            Fin.TabIndex = 5;
            Fin.Text = "Fecha fin";
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(371, 266);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(141, 76);
            btnAbrir.TabIndex = 6;
            btnAbrir.Text = "Abrir PDF";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1046, 532);
            Controls.Add(btnAbrir);
            Controls.Add(Fin);
            Controls.Add(Inicio);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnIntervalo);
            Controls.Add(btnAño);
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAño;
        private Button btnIntervalo;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Label Inicio;
        private Label Fin;
        private Button btnAbrir;
    }
}