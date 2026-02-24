using BE_516MF;
using BLL_516MF;
using Microsoft.VisualBasic;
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

namespace GUI_516MF
{
    public partial class FormProducto_516MF : Form, IObserverIdioma_516MF
    {
        BLLProducto_516MF _bllProducto;

        #region "FORMULARIOS"
        public FormProducto_516MF()
        {
            InitializeComponent();
            Idioma_516MF.Attach_516MF(this);
            _bllProducto = new BLLProducto_516MF();
            CargarGrillas();
        }
        private void CargarGrillas()
        {
            grillaProductos.DataSource = _bllProducto.ObtenerProductos_516MF().Where(x => x.cantidadProducto_516MF > 0).ToList();
            Grilla_516MF.Ajustar(grillaProductos);

            listBox1.Items.Clear();
            foreach( var item in _bllProducto.ObtenerProductos_516MF())
            {
                listBox1.Items.Add($"{item.codProducto_516MF}-{item.nombreProducto_516MF}");
            }
        }
        private void FormProducto_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void FormProducto_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        public void UpdateIdioma_516MF()
        {
            int columnas = grillaProductos.Columns.Count;
            for (int i = 0; i < columnas; i++)
            {
                grillaProductos.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProductos.grillaProductos[{i}]");
            }
            lbl1.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.lbl1");
            btnPrecio.Text = GestionIdioma_516MF.Get_516MF("FormProductos.buttons.actualizarPrecio");

            cmbBox.Items.Clear();
            for (int i = 0; i < 5; i++)
            {
                cmbBox.Items.Add(GestionIdioma_516MF.Get_516MF($"FormProductos.tipoProducto[{i}]"));
            }

            btnAgregar.Text = GestionIdioma_516MF.Get_516MF("FormProductos.buttons.cargar");
            label1.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.lblCod");
            label2.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.lblNombre");
            label3.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.tipo");
        }
        #endregion

        #region Botones
        private void btnPrecio_Click(object sender, EventArgs e)
        {
            try
            {
                var seleccionado = grillaProductos.SelectedRows[0].DataBoundItem as Producto_516MF;
                if (seleccionado == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectProduct"));

                DialogResult result = MsjNumeric_516MF.Show();
                if (result == DialogResult.Yes)
                {
                    if (!Information.IsNumeric(MsjNumeric_516MF.numero)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.valorIncorrecto"));
                    decimal valorIngresado = decimal.Parse(MsjNumeric_516MF.numero);
                    if (valorIngresado <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.valorIncorrecto"));

                    _bllProducto.ActualizarPrecio_516MF(seleccionado.codProducto_516MF, valorIngresado);
                    CargarGrillas();
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error);
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCod.Text;
                string nombre = txtNombre.Text;
                string tipo = string.Empty;

                switch (cmbBox.SelectedIndex)
                {
                    case 0: tipo = "Medicamento"; break;
                    case 1: tipo = "Anestesia"; break;
                    case 2: tipo = "Accesorio"; break;
                    case 3: tipo = "Vacuna"; break;
                    case 4: tipo = "Desparasitante"; break;
                }

                if (_bllProducto.ObtenerProductos_516MF().Any(x => x.codProducto_516MF == codigo)) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.codExiste"));

                if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(tipo)) 
                    throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));

                _bllProducto.CargarProducto_516MF(codigo, nombre, 0, 0, tipo);
                CargarGrillas();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion

    }
}