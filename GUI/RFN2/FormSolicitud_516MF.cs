using BE_516MF;
using BLL_516MF;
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

namespace GUI_516MF.RFN2
{
    public partial class FormSolicitud_516MF : Form, IObserverIdioma_516MF
    {
        BLLProducto_516MF bllProd; BLLCotizacion_516MF bLLCotizacion;

        #region FORM
        public FormSolicitud_516MF()
        {
            InitializeComponent();
            bllProd = new BLLProducto_516MF(); bLLCotizacion = new BLLCotizacion_516MF();
            Idioma_516MF.Attach_516MF(this);
            CargarForm();
        }
        private void CargarForm()
        {
            grillaProductos.DataSource = bllProd.ObtenerProductos_516MF();
            foreach(DataGridViewRow dr in grillaProductos.Rows)
            {
                if (Convert.ToInt16(dr.Cells[3].Value) < 10) dr.DefaultCellStyle.BackColor = Color.Red;
            }
            Grilla_516MF.Ajustar(grillaProductos);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaProductos.ColumnCount; i++)
            {
                grillaProductos.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProductos.grillaProductos[{i}]");
            }
            label1.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.label1");
            button1.Text = GestionIdioma_516MF.Get_516MF("FormProductos.buttons.solicitud");
        }
        private void FormSolicitud_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
            grillaProductos.ClearSelection();
        }
        private void grillaProductos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            listBox1.Items.Clear();
            if (e.RowIndex > -1)
            {
                var seleccionado = grillaProductos.SelectedRows[0].DataBoundItem as Producto_516MF;
                var proveedores = bllProd.prodProv_516MF(seleccionado);
                foreach (var p in proveedores)
                {
                    listBox1.Items.Add($"{p.CUIT_516MF}, {p.razonSocial_516MF}");
                }
            }
        }
        #endregion

        #region Botones
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaProductos.SelectedRows is null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectProduct"));
                if (listBox1.Items.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProductos.mensajeError.listVacio"));
                var prod = grillaProductos.SelectedRows[0].DataBoundItem as Producto_516MF;
                if (listBox1.SelectedItem is null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectProv"));
                var prov = listBox1.SelectedItem.ToString().Split(',')[0];
                var cotizacion = new Cotizacion_516MF();
                cotizacion.codProducto_516MF = prod.codProducto_516MF;
                cotizacion.cuit_516MF = prov;
                if(bLLCotizacion.ObtenerTodos_516MF().Any(x=> x.cuit_516MF == cotizacion.cuit_516MF && x.fecha_516MF.Date == DateTime.Now.Date && x.codProducto_516MF == cotizacion.codProducto_516MF))
                    throw new Exception(GestionIdioma_516MF.Get_516MF("errores.solicitudExiste"));
                bLLCotizacion.Guardar_516MF(cotizacion);
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.generado"), "", MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}