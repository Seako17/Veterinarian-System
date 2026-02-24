using BE_516MF;
using BLL_516MF;
using Servicios;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System.Data;

namespace GUI_516MF
{
    public partial class FormClientes_516MF : Form, IObserverIdioma_516MF
    {
        BLLCliente_516MF _bllCliente_516MF; BLLMascota_516MF _bllMascota_516MF;

        #region FORMULARIO
        public FormClientes_516MF()
        {
            InitializeComponent();
            _bllCliente_516MF = new BLLCliente_516MF();
            _bllMascota_516MF = new BLLMascota_516MF();
            Idioma_516MF.Attach_516MF(this);
            CargarGrillas();
        }
        private void CargarGrillas()
        {
            grillaClientes.DataSource = _bllCliente_516MF.ObtenerClientes_516MF();
            Grilla_516MF.Ajustar(grillaClientes);
            grillaMascotas.DataSource = _bllMascota_516MF.ObtenerMascotas_516MF();
            grillaMascotas.Columns[5].Visible = false;
            Grilla_516MF.Ajustar(grillaMascotas);
        }
        private void CargaMascotasCliente()
        {
            if (grillaClientes.Rows.Count > 0)
            {
                var seleccionado = grillaClientes.SelectedRows[0].Cells[0].Value.ToString();
                var c = _bllCliente_516MF.ObtenerClientes_516MF().FirstOrDefault(x => x.DNI_516MF == seleccionado);
                if (c != null)
                {
                    var linq = from x in _bllMascota_516MF.ObtenerMascotas_516MF() where x.Dueño_516MF == c.DNI_516MF select x;
                    grillaMascotas.DataSource = linq.ToList();
                    grillaMascotas.Columns[5].Visible = false;

                    lblMascotas.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.mascotas") + $"{c.Nombre_516MF} {c.Apellido_516MF}";
                }
            }
        }
        private void cmbEspecie_Cambio_516MF(object sender, EventArgs e)
        {
            string especie = "RazaGato"; cmbRaza.Items.Clear();
            if (cmbEspecie.Text == "Perro" || cmbEspecie.Text == "Dog") especie = "RazaPerro";
            for (int i = 0; i < 6; i++)
            {
                cmbRaza.Items.Add(GestionIdioma_516MF.Get_516MF($"FormConsultas.{especie}[{i}]"));
            }
        }
        private void grillaClientes_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            CargaMascotasCliente();
        }
        public void UpdateIdioma_516MF()
        {
            lblDNI.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.dni");
            lblNombre.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.nombreCliente");
            lblNombreMascota.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.nombreMascota");
            lblApellido.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.apellido");
            lblTel.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.telefono");
            lblEspecie.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.especie");
            lblSexo.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.sexo");
            lblRaza.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.raza");
            lblClientes.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.clientes");
            lblMascotas.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.mascotas");

            btnCliente.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.buttons.crearCliente");
            btnMascota.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.buttons.crearMascota");

            cmbEspecie.Items.Clear(); cmbSexo.Items.Clear();
            for (int i = 0; i < 2; i++)
            {
                cmbEspecie.Items.Add(GestionIdioma_516MF.Get_516MF($"FormConsultas.especie[{i}]"));
                cmbSexo.Items.Add(GestionIdioma_516MF.Get_516MF($"FormConsultas.Sexo[{i}]"));
            }
            cmbRaza.Items.Clear(); var especie = "RazaGato";

            for (int i = 0; i < 5; i++)
            {
                grillaClientes.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormConsultas.grilla[{i}]");
            }

            for (int i = 0; i < 5; i++)
            {
                grillaMascotas.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormConsultas.grillaMascota[{i}]");
            }
        }
        private void FormClientes_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        private void FormClientes_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (grillaClientes.Rows.Count > 0 && grillaClientes.SelectedRows[0].Index != -1)
            {
                var c = (grillaClientes.SelectedRows[0].DataBoundItem as Cliente_516MF);
                if (!checkBox1.Checked)
                {
                    txtMailEncrip.Text = Encriptacion_516MF.EncriptarAES_516MF(c.Email_516MF);
                }
                else
                {
                    txtMailEncrip.Text = c.Email_516MF;
                }
            }
        }
        #endregion

        #region BOTONES
        private void btnCliente_Click(object sender, EventArgs e)
        {
            try
            {
                var dni = txtDNI.Text;
                var nombre = txtNomCliente.Text;
                var apellido = txtApellido.Text;
                var email = txtEmail.Text;
                var telefono = txtTel.Text;

                _bllCliente_516MF.CargarCliente_516MF(dni, nombre, apellido, email, telefono);
                CargarGrillas();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnMascota_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaClientes.Rows.Count > 0)
                {
                    var c = (grillaClientes.SelectedRows[0].DataBoundItem as Cliente_516MF);
                    var nombre = txtNameMascota.Text;
                    var especie = string.Empty; var raza = string.Empty; var sexo = string.Empty;

                    if (cmbEspecie.SelectedIndex == 0) especie = "Gato";
                    else if (cmbEspecie.SelectedIndex == 1) especie = "Perro";

                    if (especie == "Gato")
                    {
                        switch (cmbRaza.SelectedIndex)
                        {
                            case 0: raza = "Siamés"; break;
                            case 1: raza = "Persa"; break;
                            case 2: raza = "Maine coon"; break;
                            case 3: raza = "Bengala"; break;
                            case 4: raza = "Esfinge"; break;
                            case 5: raza = "Sin raza"; break;
                        }
                    }
                    else if (especie == "Perro")
                    {
                        switch (cmbRaza.SelectedIndex)
                        {
                            case 0: raza = "Labrador"; break;
                            case 1: raza = "Pastor alemán"; break;
                            case 2: raza = "Golden retriever"; break;
                            case 3: raza = "Beagle"; break;
                            case 4: raza = "Chihuahua"; break;
                            case 5: raza = "Sin raza"; break;
                        }
                    }

                    if (cmbSexo.SelectedIndex == 0) sexo = "Macho";
                    else if (cmbSexo.SelectedIndex == 1) sexo = "Hembra";

                    _bllMascota_516MF.CargarMascota_516MF(c, nombre, especie, raza, sexo);
                    CargaMascotasCliente();
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}