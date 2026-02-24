using BLL;
using BLL_516MF;
using GUI_516MF;
using Servicios;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System.Data;
using System.Text.RegularExpressions;

namespace GUI
{
    public partial class FormUsuarios_516MF : Form, IObserverIdioma_516MF
    {
        BLLUsuario_516MF _bllUsuario; BLLPerfil_516MF bllPerfil;
        Usuario_516MF userCom;
        string modo = "Modo Consulta";
        
        #region "Formulario"
        public FormUsuarios_516MF()
        {
            InitializeComponent();
            _bllUsuario = new BLLUsuario_516MF(); bllPerfil = new BLLPerfil_516MF();
            userCom = new Usuario_516MF();
            CargarGrilla_516MF();
            btnCancel.Enabled = false;
            btnApli.Enabled = false;

            grillaUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grillaUsuarios.MultiSelect = false;

            rdButtonAct.CheckedChanged += RadioButtons_CheckedChanged;
            rdButtonAll.CheckedChanged += RadioButtons_CheckedChanged;

            CargarComboBoxRoles();

            Idioma_516MF.Attach_516MF(this);
            this.FormClosed += FormUsuarios_516MF_FormClosed;
        }
        private void FormUsuarios_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void CargarGrilla_516MF()
        {
            if (rdButtonAct.Checked)
            {
                var linq = from x in _bllUsuario.GetAll()
                           where x.Activo_516MF == true && x.Rol_516MF != "Superadmin"
                           select new
                           {
                               DNI = x.DNI_516MF,
                               Nombre = x.Nombre_516MF,
                               Apellido = x.Apellido_516MF,
                               Email = x.Email_516MF,
                               Rol = x.Rol_516MF
                           };
                grillaUsuarios.DataSource = linq.ToList();
            }
            if (rdButtonAll.Checked)
            {
                var linq = from x in _bllUsuario.GetAll()
                           where x.Rol_516MF != "Superadmin"
                           select new
                           {
                               DNI = x.DNI_516MF,
                               Nombre = x.Nombre_516MF,
                               Apellido = x.Apellido_516MF,
                               Email = x.Email_516MF,
                               Rol = x.Rol_516MF
                           };
                grillaUsuarios.DataSource = linq.ToList();
            }
            Grilla_516MF.Ajustar(grillaUsuarios);
        }
        private void RadioButtons_CheckedChanged(object sender, EventArgs e)
        {
            CargarGrilla_516MF();
        }
        private void ActualizaEnable()
        {
            btnModif.Enabled = true;
            btnCrear.Enabled = true;
            btnAltAct.Enabled = true;
            btnSalir.Enabled = true;
            btnDesbloquear.Enabled = true;
            btnApli.Enabled = false;
            btnCancel.Enabled = false;
        }
        private void FormUsuarios_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;


            FormUsuarios_516MF_Resize(sender, e);        
        }
        private void FormUsuarios_516MF_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        public void UpdateIdioma_516MF()
        {
            lblDNI.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.dni");
            lblNombre.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.nombre");
            lblUsuarios.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.usuarios");
            lblApellido.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.apellido");
            lblEmail.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.email");
            lblRol.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.labels.rol");

            btnCrear.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.crear");
            btnDesbloquear.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.desbloquear");
            btnModif.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.modificar");
            btnAltAct.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.actDesac");
            btnApli.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.aplicar");
            btnCancel.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.cancelar");
            btnSalir.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.buttons.salir");

            rdButtonAct.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.radioButtons.activos");
            rdButtonAll.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.radioButtons.todos");

            for(int i=0; i<5; i++)
            {
                grillaUsuarios.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormUsuarios.grilla[{i}]");
            }

            if (modo == "Modo Crear") txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[0]");
            if (modo == "Modo Desbloqueo") txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[1]");
            if (modo == "Modo Modificacion") txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[2]");
            if (modo == "Modo act/desac") txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[3]");
            if (modo == "Modo Consulta") txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[4]");
        }
        private void CargarComboBoxRoles()
        {
            cmboxRoles.Items.Clear();
            var perfiles = bllPerfil.ObtenerPerfiles_516MF();
            foreach(var perfil in perfiles)
            {
                cmboxRoles.Items.Add(perfil.NombrePerfil_516MF);
            }
        }
        #endregion

        #region "Botones"
        private void btnCrear_Click(object sender, EventArgs e)
        {
            modo = "Modo Crear";
            txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[0]");
            Activa_Aply_Cancel();
        }
        private void btnDesbloquear_Click(object sender, EventArgs e)
        {
            try
            {
                Activa_Aply_Cancel();
                rdButtonAll.Enabled = false;
                rdButtonAct.Enabled = false;

                lblUsuarios.Text = "Usuarios bloqueados";

                var linq = from x in _bllUsuario.GetAll()
                           where x.Bloqueado_516MF == true
                           select new
                           {
                               DNI = x.DNI_516MF,
                               Nombre = x.Nombre_516MF,
                               Apellido = x.Apellido_516MF,
                               Email = x.Email_516MF,
                               Rol = x.Rol_516MF
                           };

                grillaUsuarios.DataSource = linq.ToList();
                if (grillaUsuarios.Rows.Count == 0)
                {
                    ActualizaEnable();
                    rdButtonAll.Enabled = true;
                    rdButtonAct.Enabled = true;

                    CargarGrilla_516MF();

                    lblUsuarios.Text = "Usuarios";

                    throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noUserBlocked"));
                }

                var dni = grillaUsuarios.SelectedRows[0].Cells[0].Value.ToString();
                userCom = _bllUsuario.GetAll().FirstOrDefault(x => x.DNI_516MF == dni);
                if (userCom == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectUser"));

                modo = "Modo Desbloqueo";
                txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[1]");
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnModif_Click(object sender, EventArgs e)
        {
            try
            {
                Activa_Aply_Cancel();
                modo = "Modo Modificacion";
                txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[2]");
                var dni = grillaUsuarios.SelectedRows[0].Cells[0].Value.ToString();
                userCom = _bllUsuario.GetAll().FirstOrDefault(x => x.DNI_516MF == dni);
                if (userCom == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectUser"));

                txtDNI.Text = userCom.DNI_516MF;
                txtDNI.Enabled = false;

                txtNombre.Text = userCom.Nombre_516MF;
                txtApellido.Text = userCom.Apellido_516MF;
                txtEmail.Text = userCom.Email_516MF;
                cmboxRoles.Text = userCom.Rol_516MF;
            }
            catch(Exception ex) { MessageBox_516MF.Show(ex.Message, "Error"); }
        }
        private void btnAltAct_Click(object sender, EventArgs e)
        {
            Activa_Aply_Cancel();
            modo = "Modo act/desac";
            txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[3]");
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox_516MF.Show("", GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
        private void btnApli_Click(object sender, EventArgs e)
        {
            try
            {
                lblUsuarios.Text = "Usuarios";

                if (modo == "Modo Crear")
                {
                    CargarUsuario();
                }
                if (modo == "Modo Desbloqueo")
                {
                    DesbloqueaUsuario(userCom);
                }
                if (modo == "Modo Modificacion")
                {
                    ModificarUsuario(userCom);
                    userCom = null;
                }
                if (modo == "Modo act/desac")
                {
                    var dni = grillaUsuarios.SelectedRows[0].Cells[0].Value.ToString();
                    Usuario_516MF user = _bllUsuario.GetAll().FirstOrDefault(x => x.DNI_516MF == dni);
                    if (user != null)
                    {
                        if (user.Activo_516MF == true) _bllUsuario.Desactivar_516MF(user);
                        else { _bllUsuario.Activar_516MF(user); MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.modificado"), "", MessageBoxIcon.Information); }
                    }
                    else { throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectUser")); }
                }

                modo = "Modo Consulta";
                txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[4]");

                ActualizaEnable();
                rdButtonAll.Enabled = true;
                rdButtonAct.Enabled = true;

                CargarGrilla_516MF();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            lblUsuarios.Text = "Usuarios";
            ActualizaEnable();
            rdButtonAll.Enabled = true;
            rdButtonAct.Enabled = true;
            txtMsj.Text = GestionIdioma_516MF.Get_516MF("FormUsuarios.Modo[4]");

            CargarGrilla_516MF();
        }
        #endregion

        #region "Metodos privados"
        private void CargarUsuario()
        {
            var dni = txtDNI.Text;
            if (!Regex.IsMatch(dni, @"\d{8}$")) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.dniInvalido"));

            if (_bllUsuario.GetAll().Any(x => x.DNI_516MF == dni)) throw new Exception("El DNI ingresado ya está registrado");

            var nombre = txtNombre.Text;
            var apellido = txtApellido.Text;
            var rol = cmboxRoles.Text;
            if (nombre.Length == 0 || apellido.Length == 0 || rol.Length == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));

            var email = txtEmail.Text;

            var perfil = bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x => x.NombrePerfil_516MF == rol);

            _bllUsuario.CrearUsuario_516MF(dni, nombre, apellido, email, rol, perfil);
            MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
        }
        private void ModificarUsuario(Usuario_516MF user)
        {
            if (user == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectUser"));

            var nombre = txtNombre.Text;
            var apellido = txtApellido.Text;
            var email = txtApellido.Text;
            var rol = cmboxRoles.Text;
            if (nombre.Length == 0 || apellido.Length == 0 || email.Length == 0 || rol.Length == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));

            user.Nombre_516MF = nombre;
            user.Apellido_516MF = apellido;

            var perfil = bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x=> x.NombrePerfil_516MF == cmboxRoles.SelectedItem.ToString());

            user.Rol_516MF = rol;
            user.Email_516MF = email;
            user.Perfil_516MF = perfil.IdPerfil_516MF;

            var contra = $"{user.DNI_516MF}{user.Nombre_516MF}";
            user.Contraseña_516MF = Encriptacion_516MF.Hashear_SHA256(contra);

            _bllUsuario.Actualizar_516MF(user);
            MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.modificado"), "", MessageBoxIcon.Information);
        }
        private void DesbloqueaUsuario(Usuario_516MF user)
        {
            _bllUsuario.DesbloquearUsuario_516MF(user);
            MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.modificado"), "", MessageBoxIcon.Information);
        }
        private void Activa_Aply_Cancel()
        {
            btnAltAct.Enabled = false;
            btnCrear.Enabled = false;
            btnModif.Enabled = false;
            btnSalir.Enabled = false;
            btnDesbloquear.Enabled = false;
            btnApli.Enabled = true;
            btnCancel.Enabled = true;
        }
        #endregion
    }
}