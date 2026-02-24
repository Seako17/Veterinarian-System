using BLL_516MF;
using Servicios_516MF.Composite;
using Servicios_516MF.Observer;

namespace GUI_516MF
{
    public partial class FormPerfiles_516MF : Form, IObserverIdioma_516MF
    {
        BLLPerfil_516MF _bllPerfil; BLLFamilia_516MF _bllFamilia; BLLPermiso_516MF _bllPermiso;
        PermisoComponente_516MF seleccionado;

        #region FORMULARIO
        public FormPerfiles_516MF()
        {
            InitializeComponent();
            _bllPerfil = new BLLPerfil_516MF(); _bllFamilia = new BLLFamilia_516MF(); _bllPermiso = new BLLPermiso_516MF();
            CargarListBox_516MF();
            Actualizar();
            Idioma_516MF.Attach_516MF(this);
        }
        private void FormPerfiles_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }
        private void FormPerfiles_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void CargarListBox_516MF()
        {
            foreach (var permiso in _bllPermiso.ObtenerTodos_516MF())
            {
                listBox1.Items.Add(permiso);
            }
        }
        private void listBox1_MouseClick(object sender, MouseEventArgs e)
        {
            seleccionado = null;
        }
        public void UpdateIdioma_516MF()
        {
            lblPermisos.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.labels.permiso");
            lblNomFam.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.labels.nombre");
            lblNomPerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.labels.nombre");
            lblFamilia.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.labels.familia");
            lblPerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.labels.perfil");

            btnCrearFamilia.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.familia");
            btnCrearPerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.perfil");
            btnElimFamilia.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.eliminar");
            btnElimDePerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.eliminar");
            AsigaAPerfil.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.asignar");
            AsignaAFamilia.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.asignar");
            btnSelect.Text = GestionIdioma_516MF.Get_516MF("FormPerfiles.buttons.seleccionar");
        }
        #endregion

        #region FUNCIONES PRIVADAS
        private void Actualizar()
        {
            CargarTreeViewFamilias_516MF();
            CargarTreeViewPerfiles_516MF();
        }

        private void CargarTreeViewPerfiles_516MF()
        {
            treeViewPerfil.Nodes.Clear();
            var perfiles = _bllPerfil.ObtenerPerfiles_516MF();

            foreach (var permiso in perfiles)
            {
                TreeNode nodo = CrearNodoPerfil(permiso);
                treeViewPerfil.Nodes.Add(nodo);
            }
            treeViewPerfil.ExpandAll();
        }

        private TreeNode CrearNodoPerfil(Perfil_516MF perfil)
        {
            TreeNode nodo = new TreeNode(perfil.NombrePerfil_516MF);
            nodo.Tag = perfil;

            if (perfil is Perfil_516MF)
            {
                var hijos = perfil.ObtenerPermisos();
                foreach (var hijo in hijos)
                {
                    nodo.Nodes.Add(CrearNodoComponente(hijo));
                }
            }
            return nodo;
        }

        private TreeNode CrearNodoComponente(PermisoComponente_516MF componente)
        {
            TreeNode nodo = new TreeNode(componente.nombre);
            nodo.Tag = componente;

            if (componente is Familia_516MF)
            {
                var hijos = componente.ObtenerHijos();
                if (hijos != null)
                {
                    foreach (var hijo in hijos)
                    {
                        nodo.Nodes.Add(CrearNodoComponente(hijo));
                    }
                }
            }
            return nodo;
        }
        private void CargarTreeViewFamilias_516MF()
        {
            treeViewFamilia.Nodes.Clear();
            var familias = _bllFamilia.ObtenerFamilias_516MF();

            foreach (var familia in familias)
            {
                TreeNode nodo = CrearNodoComponente(familia);
                treeViewFamilia.Nodes.Add(nodo);
            }

            treeViewFamilia.ExpandAll();
        }
        #endregion

        #region BOTONES FAMILIA
        private void btnCrearFamilia_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNomFam.Text;
                Familia_516MF familia = new Familia_516MF();
                familia.nombre = nombre;
                _bllFamilia.CrearFamilia_516MF(familia);
                Actualizar();
                txtNomFam.Clear();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void AsignaAFamilia_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFamilia.SelectedNode == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
                Familia_516MF familia = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewFamilia.SelectedNode.Text);

                if (treeViewFamilia.SelectedNode.Parent != null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noEsHijoDirecto"));

                if (seleccionado == null)
                {
                    if(listBox1.SelectedItem == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
                    var patente = (PermisoComponente_516MF)listBox1.SelectedItem;
                    _bllFamilia.AgregarHijo_516MF(familia, patente);
                }
                else
                {
                    _bllFamilia.AgregarHijo_516MF(familia, seleccionado);
                }
                seleccionado = null;
                Actualizar();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFamilia.SelectedNode == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
                seleccionado = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewFamilia.SelectedNode.Text);
                listBox1.ClearSelected();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnElimFamilia_Click(object sender, EventArgs e)
        {
            try
            {
                PermisoComponente_516MF permComponente;
                if (treeViewFamilia.SelectedNode == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));

                if (treeViewFamilia.SelectedNode.Parent == null)
                {
                    permComponente = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewFamilia.SelectedNode.Text);
                    _bllFamilia.EliminarFamilia_516MF(permComponente as Familia_516MF);
                }
                else
                {
                    if (treeViewFamilia.SelectedNode.Parent.Parent != null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noEsHijoDirecto"));

                    permComponente = _bllPermiso.ObtenerTodos_516MF().FirstOrDefault(z => z.nombre == treeViewFamilia.SelectedNode.Text);
                    if (permComponente == null)
                    {
                        permComponente = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewFamilia.SelectedNode.Text);
                    }
                    Familia_516MF familia = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewFamilia.SelectedNode.Parent.Text);
                    _bllFamilia.EliminarHijoFamilia_516MF(familia, permComponente);

                }
                Actualizar();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion

        #region BOTONES PERFIL
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNomPerfil.Text;
                Perfil_516MF perfil = new Perfil_516MF(nombre);
                _bllPerfil.CrearPerfil_516MF(perfil);
                Actualizar();
                txtNomPerfil.Clear();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void AsigaAPerfil_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewPerfil.SelectedNode == null || treeViewPerfil.SelectedNode.Parent != null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPerfil"));
                Perfil_516MF perfil = _bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x => x.NombrePerfil_516MF == treeViewPerfil.SelectedNode.Text);

                if (seleccionado == null)
                {
                    if(listBox1.SelectedItem == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));
                    var item = listBox1.SelectedItem.ToString();
                    var partes = item.Split('-');
                    var patente = _bllPermiso.ObtenerTodos_516MF().FirstOrDefault(z => z.idPermiso_516MF == Convert.ToInt16(partes[0]));
                    _bllPerfil.AgregarHijoPerfil_516MF(perfil, patente);
                }
                else
                {
                    _bllPerfil.AgregarHijoPerfil_516MF(perfil, seleccionado);
                }
                Actualizar();
                seleccionado = null;
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnElimDePerfil_Click(object sender, EventArgs e)
        {
            try
            {
                PermisoComponente_516MF permComponente; Perfil_516MF perfil;

                if (treeViewPerfil.SelectedNode == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.perfiles.selectPermiso"));

                if (treeViewPerfil.SelectedNode.Parent == null)
                {
                    perfil = _bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x => x.NombrePerfil_516MF == treeViewPerfil.SelectedNode.Text);
                    _bllPerfil.EliminarPerfil_516MF(perfil);
                }
                else
                {
                    if (treeViewPerfil.SelectedNode.Parent.Parent == null)
                    {
                        perfil = _bllPerfil.ObtenerPerfiles_516MF().FirstOrDefault(x => x.NombrePerfil_516MF == treeViewPerfil.SelectedNode.Parent.Text);

                        permComponente = _bllPermiso.ObtenerTodos_516MF().FirstOrDefault(z => z.nombre == treeViewPerfil.SelectedNode.Text);
                        if (permComponente == null)
                        {
                            permComponente = _bllFamilia.ObtenerFamilias_516MF().FirstOrDefault(x => x.nombre == treeViewPerfil.SelectedNode.Text);
                        }
                        _bllPerfil.EliminarHijoPerfil_516MF(perfil, permComponente);
                    }
                    else
                    {
                        throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noEsHijoDirecto"));
                    }
                }
                seleccionado = null;
                Actualizar();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}