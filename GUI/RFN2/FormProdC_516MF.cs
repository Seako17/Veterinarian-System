using BE_516MF;
using BLL;
using BLL_516MF;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF.RFN2
{
    public partial class FormProdC_516MF : Form, IObserverIdioma_516MF
    {
        BLLProducto_516MF _bllProducto;

        #region FORM
        public FormProdC_516MF()
        {
            InitializeComponent();
            _bllProducto = new BLLProducto_516MF();
            CargarGrilla();
            Idioma_516MF.Attach_516MF(this);
        }
        private void CargarGrilla()
        {
            var lista = _bllProducto.TodosProductosC_516MF();
            var resultado = lista.Select(x => new
            {
                ID = x.id_516MF,
                Codigo = x.codProducto_516MF,
                Nombre = x.nombreProducto_516MF,
                Precio = x.precioProducto_516MF,
                Existencias = x.cantidadProducto_516MF,
                Tipo = x.tipoProducto_516MF,
                Fecha = x.fechaCambio_516MF,
                Activo = x.activo_516MF
            }).ToList();
            grillaProdC.DataSource = resultado;
            foreach (var x in _bllProducto.ObtenerProductos_516MF())
            {
                comboBox1.Items.Add(x.codProducto_516MF);
            }
            Grilla_516MF.Ajustar(grillaProdC);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 1; i < grillaProdC.Columns.Count; i++)
            {
                grillaProdC.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormCambios.grilla[{i-1}]");
            }

            lblCod.Text = GestionIdioma_516MF.Get_516MF("FormCambios.labels.codP");
            lblFin.Text = GestionIdioma_516MF.Get_516MF("FormCambios.labels.fin");
            lblInicio.Text = GestionIdioma_516MF.Get_516MF("FormCambios.labels.inicio");
            ///////////////////////////////////////////////////////////////////////////////
            btnAplicar.Text = GestionIdioma_516MF.Get_516MF("FormCambios.botones.aplicar");
            btnLimpiar.Text = GestionIdioma_516MF.Get_516MF("FormCambios.botones.limpiar");
            btnActivar.Text = GestionIdioma_516MF.Get_516MF("FormCambios.botones.activar");
            btnSalir.Text = GestionIdioma_516MF.Get_516MF("FormCambios.botones.salir");
            checkBox1.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.Buttons.checkBox");
        }
        private void FormProdC_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void FormProdC_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        #endregion

        #region Funciones
        private void Consulta(string cod)
        {
            var prodC = _bllProducto.TodosProductosC_516MF();
            var query = prodC.Where(x => x.codProducto_516MF.StartsWith(cod));

            if (checkBox1.Checked) query = query.Where(x => x.fechaCambio_516MF.Date >= dateInicio.Value.Date && x.fechaCambio_516MF.Date <= dateFin.Value.Date);
            var resultado = query.Select(x => new
            {
                Codigo = x.codProducto_516MF,
                Nombre = x.nombreProducto_516MF,
                Precio = x.precioProducto_516MF,
                Existencias = x.cantidadProducto_516MF,
                Tipo = x.tipoProducto_516MF,
                Fecha = x.fechaCambio_516MF,
                Activo = x.activo_516MF
            }).ToList();

            if (resultado.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCambios.msj"));
            grillaProdC.DataSource = resultado;
        }
        #endregion

        #region Botones
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                string cod = comboBox1.Text;
                Consulta(cod);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "", MessageBoxIcon.Warning); CargarGrilla(); }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), "", MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
        private void btnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                if(grillaProdC.Rows.Count > 0)
                {
                    if (grillaProdC.SelectedRows[0].DataBoundItem == null) throw new Exception(GestionIdioma_516MF.Get_516MF("Error"));
                    var id = grillaProdC.SelectedRows[0].Cells[0].Value.ToString();
                    var cod = grillaProdC.SelectedRows[0].Cells[1].Value.ToString();
                    bool actC = Convert.ToBoolean(grillaProdC.SelectedRows[0].Cells[7].Value);
                    if (actC) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCambios.error"));
                    _bllProducto.ActivarVersion_516MF(id, cod);
                    CargarGrilla();
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}