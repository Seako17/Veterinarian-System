using BE_516MF;
using BLL_516MF;
using GUI;
using Servicios.Singleton;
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

namespace GUI_516MF.ServicioUsuario
{
    public partial class FormRecuperar_516MF : Form, IObserverIdioma_516MF
    {
        BLLDV_516MF _bllDV;
        public FormRecuperar_516MF()
        {
            InitializeComponent();
            Idioma_516MF.Attach_516MF(this);
            _bllDV = new BLLDV_516MF();
        }
        public void UpdateIdioma_516MF()
        {
            btnRecalcula.Text = GestionIdioma_516MF.Get_516MF("FormRecuperar.botones[0]");
            btnRestore.Text = GestionIdioma_516MF.Get_516MF("FormRecuperar.botones[1]");
            btnSalir.Text = GestionIdioma_516MF.Get_516MF("FormRecuperar.botones[2]");
            label1.Text = GestionIdioma_516MF.Get_516MF("FormRecuperar.label");
        }
        private void FormRecuperar_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);

            var lista = _bllDV.Comparar_516MF();
            if(lista.Count > 0)
            {
                string list = string.Empty;
                foreach(var item in lista)
                {
                    list += $"{item.ToString()} - ";
                }
                list = list.Substring(0, list.Length - 3);
                MessageBox_516MF.Show($"{GestionIdioma_516MF.Get_516MF("FormRecuperar.label")}: {list}", "Error", MessageBoxIcon.Error);
            }
        }

        #region Botones
        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), "", MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Idioma_516MF.Detach_516MF(this);
                SessionManager_516MF.Instancia.Logout_516MF();

                foreach (Form x in this.MdiParent.MdiChildren)
                {
                    if (x is not MainForm_516MF)
                    {
                        x.Close();
                    }
                }
            }
        }
        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "SQL Backup Files (*.bak)|*.bak";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        if(openFileDialog.FileName == string.Empty) throw new Exception("Error");

                        BLLBackRestore_516MF bll = new BLLBackRestore_516MF();
                        bll.Restorear_516MF(openFileDialog.FileName);
                        MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("FormBackRestore.msjR"), "", MessageBoxIcon.Information);
                    }
                }
                SessionManager_516MF.Instancia.Logout_516MF();

                foreach (Form x in this.MdiParent.MdiChildren)
                {
                    if (x is not MainForm_516MF)
                    {
                        x.Close();
                    }
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnRecalcula_Click(object sender, EventArgs e)
        {
            BLLDV_516MF bll = new BLLDV_516MF();
            foreach(var item in bll.Comparar_516MF())
            {
                DigitoVerificadror_516MF dv = bll.ObtenerTodos_516MF().First(x => x.nombreTabla_516MF == item);
                bll.Guardar_516MF(dv.nombreTabla_516MF);
            }
            SessionManager_516MF.Instancia.Logout_516MF();

            foreach (Form x in this.MdiParent.MdiChildren)
            {
                if (x is not MainForm_516MF)
                {
                    x.Close();
                }
            }
        }
        #endregion

    }
}