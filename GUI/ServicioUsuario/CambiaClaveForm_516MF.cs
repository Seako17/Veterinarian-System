using BLL;
using GUI_516MF;
using Microsoft.VisualBasic.ApplicationServices;
using Servicios;
using Servicios.Singleton;
using Servicios_516MF;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace GUI
{
    public partial class CambiaClaveForm_516MF : Form, IObserverIdioma_516MF
    {
        BLLUsuario_516MF _bllUsuario;
        
        #region "Formulario"
        public CambiaClaveForm_516MF()
        {
            InitializeComponent();
            _bllUsuario = new BLLUsuario_516MF();

            Idioma_516MF.Attach_516MF(this);
        }
        private void CambiaClaveForm_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtPass.PasswordChar = '\0';
                txtNva.PasswordChar = '\0';
                txtConfirm.PasswordChar = '\0';
            }
            else
            {
                txtNva.PasswordChar = '*';
                txtPass.PasswordChar = '*';
                txtConfirm.PasswordChar= '*';
            }
        }
        public void UpdateIdioma_516MF()
        {
            label1.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.labels.actual");
            label2.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.labels.nueva");
            label3.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.labels.confirmar");
            cambiaBTN.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.buttons.cambiar");
            cancelaBTN.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.buttons.cancelar");
            checkBox1.Text = GestionIdioma_516MF.Get_516MF("CambiaClaveForm.checkbox.mostrar");
        }
        #endregion

        #region "Botones"
        private void cancelaBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cambiaBTN_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SessionManager_516MF.Instancia.Logueado_516MF()) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.sesionNoIniciada"));

                var user = SessionManager_516MF.Instancia.User;

                if (!Encriptacion_516MF.Hashear_SHA256(txtPass.Text).Equals(user.Contraseña_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.contraseñaIncorrecta"));

                if (txtPass.Text == txtNva.Text) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.enUso"));

                if (txtConfirm.Text != txtNva.Text) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.contraseñasDistintas"));

                _bllUsuario.CambiarClave_516MF(user.Username_516MF, txtNva.Text);

                MDI_516MF mdiForm = this.MdiParent as MDI_516MF;
                mdiForm.ActualizarItems();

                this.Close();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}