using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Servicios.Singleton;
using Servicios_516MF.Observer;

namespace GUI
{
    public partial class MainForm_516MF : Form, IObserverIdioma_516MF
    {
        public MainForm_516MF()
        {
            InitializeComponent();

            Idioma_516MF.Attach_516MF(this);
        }

        public void UpdateIdioma_516MF()
        {
            label1.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.bienvenido");
        }

        private void MainForm_516MF_Load(object sender, EventArgs e)
        {
            this.Size = new Size(this.Parent.Width, this.Parent.Height);
            this.FormBorderStyle = FormBorderStyle.None;
            MainForm_516MF_Resize(sender, e);
        }

        private void MainForm_516MF_Resize(object sender, EventArgs e)
        {
            pictureBox1.Location = new Point(this.Width - pictureBox1.Width - 10, this.Height - pictureBox1.Height - 10);
            label1.Location = new Point(10, this.ClientSize.Height - label1.Height - 10);
        }
    }
}