namespace GUI_516MF
{
    partial class FormBackRestore_516MF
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
            button1 = new Button();
            button2 = new Button();
            txtBackUp = new TextBox();
            txtRestore = new TextBox();
            btnHacer = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(313, 95);
            button1.Name = "button1";
            button1.Size = new Size(34, 21);
            button1.TabIndex = 0;
            button1.Text = "...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(313, 168);
            button2.Name = "button2";
            button2.Size = new Size(34, 21);
            button2.TabIndex = 1;
            button2.Text = "...";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // txtBackUp
            // 
            txtBackUp.Location = new Point(52, 95);
            txtBackUp.Name = "txtBackUp";
            txtBackUp.ReadOnly = true;
            txtBackUp.Size = new Size(237, 23);
            txtBackUp.TabIndex = 2;
            // 
            // txtRestore
            // 
            txtRestore.Location = new Point(52, 166);
            txtRestore.Name = "txtRestore";
            txtRestore.ReadOnly = true;
            txtRestore.Size = new Size(237, 23);
            txtRestore.TabIndex = 3;
            // 
            // btnHacer
            // 
            btnHacer.Location = new Point(52, 226);
            btnHacer.Name = "btnHacer";
            btnHacer.Size = new Size(75, 23);
            btnHacer.TabIndex = 4;
            btnHacer.Text = "button3";
            btnHacer.UseVisualStyleBackColor = true;
            btnHacer.Click += btnHacer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 77);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 5;
            label1.Text = "BackUp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 148);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 6;
            label2.Text = "Restore:";
            // 
            // FormBackRestore_516MF
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(855, 478);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHacer);
            Controls.Add(txtRestore);
            Controls.Add(txtBackUp);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "FormBackRestore_516MF";
            Text = "FormBackUpRestore_516MF";
            FormClosed += FormBackRestore_516MF_FormClosed;
            Load += FormBackRestore_516MF_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox txtBackUp;
        private TextBox txtRestore;
        private Button btnHacer;
        private Label label1;
        private Label label2;
    }
}