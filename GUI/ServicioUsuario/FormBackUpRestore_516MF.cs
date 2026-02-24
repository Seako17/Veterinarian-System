using BLL_516MF;
using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF
{
    public partial class FormBackRestore_516MF : Form, IObserverIdioma_516MF
    {
        BLLBackRestore_516MF _bll = new BLLBackRestore_516MF();

        #region FORM
        public FormBackRestore_516MF()
        {
            InitializeComponent();
            Idioma_516MF.Attach_516MF(this);
        }
        private void FormBackRestore_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        public void UpdateIdioma_516MF()
        {
            btnHacer.Text = GestionIdioma_516MF.Get_516MF("FormBackRestore.btn");
        }
        private void FormBackRestore_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        #endregion

        #region Botones
        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtBackUp.Text = folderDialog.SelectedPath;
                    txtRestore.Text = string.Empty;
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "SQL Backup Files (*.bak)|*.bak";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtRestore.Text = openFileDialog.FileName;
                    txtBackUp.Text = string.Empty;
                }
            }
        }
        private void btnHacer_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBackUp.Text == string.Empty && txtRestore.Text == string.Empty)
                {
                    throw new Exception("Error");
                }
                else if (txtRestore.Text != string.Empty)
                {
                    _bll.Restorear_516MF(txtRestore.Text);
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("FormBackRestore.msjR"), "", MessageBoxIcon.Information);
                }
                else if (txtBackUp.Text != string.Empty)
                {
                    _bll.BackUpear_516MF(txtBackUp.Text);
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("FormBackRestore.msjB"),"",MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}