using BE_516MF;
using BLL_516MF;
using Servicios;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System.Data;
using System.Text.RegularExpressions;

namespace GUI_516MF
{
    public partial class FormConsultas_516MF : Form, IObserverIdioma_516MF
    {
        BLLCliente_516MF _bllCliente_516MF;
        BLLMascota_516MF _bllMascota_516MF;
        BLLConsulta_516MF _bllConsulta_516MF;

        #region "FORM"
        public FormConsultas_516MF()
        {
            InitializeComponent();
            EnableBotones(false);
            Idioma_516MF.Attach_516MF(this);

            _bllCliente_516MF = new BLLCliente_516MF();
            _bllMascota_516MF = new BLLMascota_516MF();
            _bllConsulta_516MF = new BLLConsulta_516MF();

            grillaClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grillaClientes.MultiSelect = false;
            grillaMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grillaMascotas.MultiSelect = false;

            CargarGrillas();
            this.FormClosed += FormConsultas_516MF_FormClosed;
        }

        private void FormConsultas_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void FormConsultas_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        private void CargarGrillas()
        {
            grillaClientes.DataSource = _bllCliente_516MF.ObtenerClientes_516MF();
            Grilla_516MF.Ajustar(grillaClientes);
            grillaMascotas.DataSource = _bllMascota_516MF.ObtenerMascotas_516MF();
            grillaMascotas.Columns[5].Visible = false;
            Grilla_516MF.Ajustar(grillaMascotas);
        }
        private void EnableBotones(bool flag)
        {
            btnAceptar.Enabled = flag;
            btnCancelar.Enabled = flag;
            btnConsultaCrear.Enabled = !flag;
            lblMotivo.Visible = flag;
            cmbBoxMotivos.Visible = flag;
        }
        public void UpdateIdioma_516MF()
        {
            
            lblMotivo.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.motivo");
            lblClientes.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.clientes");
            lblMascotas.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.labels.mascotas");
            ////////////////////////////////////////////////////////////////////////////////Buttons
            btnConsultaCrear.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.buttons.crearConsulta");
            btnAceptar.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.buttons.aceptar");
            btnCancelar.Text = GestionIdioma_516MF.Get_516MF("FormConsultas.buttons.cancelar");
            ////////////////////////////////////////////////////////////////////////////////Grillas
            for (int i = 0; i < 5; i++)
            {
                grillaClientes.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormConsultas.grilla[{i}]");
            }

            for (int i = 0; i < 5; i++)
            {
                grillaMascotas.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormConsultas.grillaMascota[{i}]");
            }

            int items = cmbBoxMotivos.Items.Count; cmbBoxMotivos.Items.Clear();
            for (int i = 0; i < items; i++)
            {
                cmbBoxMotivos.Items.Add(GestionIdioma_516MF.Get_516MF($"FormConsultas.Motivos[{i}]"));
            }
        }
        private void grillaClientes_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            CargaMascotasCliente();
        }
        private void CargaMascotasCliente()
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
        #endregion

        #region "BOTONES"
        private void btnConsultaCrear_Click(object sender, EventArgs e)
        {
            EnableBotones(true);
            MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.selectPet"), "", MessageBoxIcon.Exclamation);
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaClientes.Rows.Count > 0 && grillaMascotas.Rows.Count > 0)
                {
                    var cliente = grillaClientes.SelectedRows[0].DataBoundItem as Cliente_516MF;
                    var mascota = grillaMascotas.SelectedRows[0].DataBoundItem as Mascota_516MF;

                    if (cliente == null) throw new Exception(GestionIdioma_516MF.Get_516MF("FormConsultas.mensajes.selectCliente"));
                    if (mascota == null) throw new Exception(GestionIdioma_516MF.Get_516MF("FormConsultas.mensajes.selectMascota"));

                    var motivo = cmbBoxMotivos.Text;
                    if (motivo == string.Empty) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));

                    switch (cmbBoxMotivos.SelectedIndex)
                    {
                        case 0: motivo = "Vacunación"; break;
                        case 1: motivo = "Control general"; break;
                        case 2: motivo = "Desparasitación"; break;
                        case 3: motivo = "Síntomas extraños"; break;
                        case 4: motivo = "Castración"; break;
                        default: throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
                    }

                    var fecha = DateOnly.FromDateTime(DateTime.Now);

                    var consultas = from x in _bllConsulta_516MF.GetAll_516MF() where x.Fecha_516MF == DateOnly.FromDateTime(DateTime.Now) select x;

                    if (consultas.Any(x => x.Mascota_516MF == mascota.NroMascota_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.consultaMismoDia"));

                    _bllConsulta_516MF.CrearConsulta_516MF(cliente.DNI_516MF, mascota.NroMascota_516MF, motivo, fecha, false);
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            EnableBotones(false);
        }
        #endregion
    }
}