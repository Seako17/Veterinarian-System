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

namespace GUI_516MF.RFN2
{
    public partial class FormOrdenCompra_516MF : Form, IObserverIdioma_516MF
    {
        BLLCotizacion_516MF bllCotizacion; BLLOrdenCompra_516MF bllOrden;
        List<ProductoOrden_516MF> productosOrden;
        FormPago_516MF frmPago;

        #region FORM
        public FormOrdenCompra_516MF()
        {
            InitializeComponent();
            bllCotizacion = new BLLCotizacion_516MF(); bllOrden = new BLLOrdenCompra_516MF();
            productosOrden = new List<ProductoOrden_516MF>();
            Idioma_516MF.Attach_516MF(this);
            CargarForm();
            CargarPedidos();
        }
        private void CargarForm()
        {
            grillaSolicitud.DataSource = bllCotizacion.ObtenerTodos_516MF();
            Grilla_516MF.Ajustar(grillaSolicitud);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaSolicitud.ColumnCount; i++)
            {
                grillaSolicitud.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormOrdenCompra.grilla[{i}]");
            }

            lblPrecio.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.lblPrecio");
            lblCantidad.Text = GestionIdioma_516MF.Get_516MF("FormProductos.labels.lblCantidad");
            label1.Text = GestionIdioma_516MF.Get_516MF("FormOrdenCompra.label");

            btnAceptar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button1");
            btnCancelar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button2");
            btnEliminar.Text = GestionIdioma_516MF.Get_516MF("FormOrdenCompra.boton[0]");
            btnGenerar.Text = GestionIdioma_516MF.Get_516MF("FormOrdenCompra.boton[1]");

            if (grillaPedido.Rows.Count > 0)
            {
                for (int i = 0; i < grillaPedido.ColumnCount; i++)
                {
                    grillaPedido.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormOrdenCompra.grilla2[{i}]");
                }
            }
        }
        private void FormOrdenCompra_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        private void FormOrdenCompra_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void CargarPedidos()
        {
            if (productosOrden.Count == 0)
            {
                grillaPedido.Visible = false;
                btnEliminar.Visible = false;
                btnGenerar.Visible = false;
                label1.Visible = false;
            }
            else
            {
                grillaPedido.Visible = true;
                btnEliminar.Visible = true;
                btnGenerar.Visible = true;
                label1.Visible = true;
                grillaPedido.DataSource = productosOrden.ToArray();
                this.UpdateIdioma_516MF();
                Grilla_516MF.Ajustar(grillaPedido);
            }
        }
        #endregion

        #region Botones
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaSolicitud.SelectedRows.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF(""));
                if (!Information.IsNumeric(txtPrecio.Text)) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProductos.mensajeError.precioString"));
                var precio = decimal.Parse(txtPrecio.Text);
                if (precio < 1000) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProductos.mensajeError.precioBajo"));
                var cantidad = Convert.ToInt32(numeric.Value);
                if (cantidad <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.valorIncorrecto"));

                var proveedor = grillaSolicitud.SelectedRows[0].Cells[1].Value.ToString();
                var producto = grillaSolicitud.SelectedRows[0].Cells[2].Value.ToString();
                ProductoOrden_516MF p = new ProductoOrden_516MF
                {
                    codProducto_516MF = producto,
                    cantidad_516MF = cantidad,
                    precio_516MF = precio,
                    proveedor_516MF = proveedor
                };

                if (productosOrden.Any(x => x.proveedor_516MF == p.proveedor_516MF && x.codProducto_516MF == p.codProducto_516MF))
                    throw new Exception(GestionIdioma_516MF.Get_516MF("FormOrdenCompra.error[0]"));

                productosOrden.Add(p);
                CargarPedidos();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaPedido.Rows.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormOrdenCompra.error[1]"));
                var agrupados = productosOrden.GroupBy(p => p.proveedor_516MF).ToDictionary(g => g.Key, g => g.ToList());

                foreach (var grupo in agrupados)
                {
                    string proveedor = grupo.Key;
                    List<ProductoOrden_516MF> productos = grupo.Value;

                    bllOrden.Generar_516MF(proveedor, productos);
                }
                productosOrden.Clear();
                CargarPedidos();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.generado"), "", MessageBoxIcon.Information);

                if (frmPago != null) frmPago.Close();
                frmPago = new FormPago_516MF();
                frmPago.MdiParent = this.MdiParent;
                frmPago.Show();
                frmPago.UpdateIdioma_516MF();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaPedido.Rows.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormOrdenCompra.error[1]"));
                var prod = grillaPedido.SelectedRows[0].DataBoundItem as ProductoOrden_516MF;
                productosOrden.Remove(prod);
                CargarPedidos();
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }
        #endregion

    }
}