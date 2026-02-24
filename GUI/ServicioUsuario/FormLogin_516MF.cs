using BLL;
using BLL_516MF;
using GUI_516MF;
using GUI_516MF.ServicioUsuario;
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

namespace GUI
{
    public partial class FormLogin_516MF : Form, IObserverIdioma_516MF
    {
        BLLUsuario_516MF bllUsuario; BLLDV_516MF _bllDV;

        #region "Formulario"
        public FormLogin_516MF()
        {
            InitializeComponent();

            bllUsuario = new BLLUsuario_516MF(); _bllDV = new BLLDV_516MF();
            Idioma_516MF.Attach_516MF(this);
        }
        public void UpdateIdioma_516MF()
        {
            label1.Text = GestionIdioma_516MF.Get_516MF("FormLogin.labels.username");
            label2.Text = GestionIdioma_516MF.Get_516MF("FormLogin.labels.password");
            button1.Text = GestionIdioma_516MF.Get_516MF("FormLogin.buttons.ingresar");
            button2.Text = GestionIdioma_516MF.Get_516MF("FormLogin.buttons.salir");
        }
        private void FormLogin_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.Parent.Width, this.Parent.Height);
        }

        #endregion

        #region "Botones"
        private void btnCancelar_0516MF(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnIngresar_516MF(object sender, EventArgs e)
        {
            try
            {
                bllUsuario.Login_0516MF(txtUsername.Text, contraTxtBox.Text);

                if(_bllDV.Comparar_516MF().Count > 0)
                {
                    if (SessionManager_516MF.Instancia.User.Rol_516MF == "Administrador" || SessionManager_516MF.Instancia.User.Rol_516MF == "Superadmin")
                    {
                        FormRecuperar_516MF frm = new FormRecuperar_516MF();
                        frm.MdiParent = this.MdiParent;
                        frm.Show();
                        frm.UpdateIdioma_516MF();
                    }
                    else { bllUsuario.LogOut_516MF(); throw new Exception(GestionIdioma_516MF.Get_516MF("FormRecuperar.errorU")); }
                }

                MDI_516MF mdiForm = this.MdiParent as MDI_516MF;
                mdiForm.ActualizarItems();

                this.Close();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}