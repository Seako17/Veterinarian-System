using BE_516MF;
using BLL_516MF;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System.Data;
using System.Text.RegularExpressions;

namespace GUI_516MF
{
    public partial class FormCobro_516MF : Form, IObserverIdioma_516MF
    {
        BLLAtencion_516MF _bllAtencion;
        BLLProducto_516MF _bllProductos;
        BLLFactura_516MF _bllFactura;
        Atencion_516MF atencion; ProductoAtencion_516MF producto; Producto_516MF p;
        int cantidad;

        #region FORMULARIO
        public FormCobro_516MF()
        {
            InitializeComponent();
            _bllAtencion = new BLLAtencion_516MF();
            _bllProductos = new BLLProducto_516MF();
            _bllFactura = new BLLFactura_516MF();
            CargarGrilla();
            Idioma_516MF.Attach_516MF(this);
            grillaProductosAtencion.Visible = false;
        }
        private void CargarGrilla()
        {
            var linq = from x in _bllAtencion.ObtenerAtencion_516MF() where x.Cobrado_516MF == false select x;
            grillaAtenciones.DataSource = linq.ToList();
            grillaAtenciones.Columns[4].Visible = false;
            Grilla_516MF.Ajustar(grillaAtenciones);
            grillaProductos.DataSource = _bllProductos.ObtenerProductos_516MF().Where(x => x.precioProducto_516MF > 0 && x.cantidadProducto_516MF > 0).ToList();
            Grilla_516MF.Ajustar(grillaProductos);
        }
        public void UpdateIdioma_516MF()
        {
            int columnas = grillaAtenciones.Columns.Count - 1;
            for (int i = 0; i < columnas; i++)
            {
                grillaAtenciones.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormAtenciones.grillaAtenciones[{i}]");
            }

            lblAtenciones.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.atenciones");
            lblProductos.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.productos");
            lblPago.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.pago");
            lblNroTarjeta.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.nroTarjeta");
            lblVencimiento.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.vencimiento");

            btnAgregar.Text = GestionIdioma_516MF.Get_516MF("FormCobro.buttons.agregar");
            btnCobrar.Text = GestionIdioma_516MF.Get_516MF("FormCobro.buttons.cobrar");
            btnEliminar.Text = GestionIdioma_516MF.Get_516MF("FormProveedores.buttons[1]");
            btnGeneraFactura.Text = GestionIdioma_516MF.Get_516MF("FormCobro.buttons.facturar");

            columnas = grillaProductos.Columns.Count;
            for (int i = 0; i < columnas; i++)
            {
                grillaProductos.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProductos.grillaProductos[{i}]");
            }

            if(grillaProductosAtencion.Rows.Count > 0)
            {
                for (int i = 0; i < grillaProductosAtencion.Columns.Count; i++)
                {
                    grillaProductosAtencion.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProductos.grillaProdAtencion[{i}]");
                }
                grillaProductosAtencion.Visible = true;
            }
            else
            {
                grillaProductosAtencion.Visible = false;
            }
        }
        private void FormCobro_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }
        private void FormCobro_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void grillaAtenciones_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grillaAtenciones.Rows.Count > 0)
            {
                var nroAtencion = Convert.ToInt16(grillaAtenciones.SelectedRows[0].Cells[0].Value);
                atencion = _bllAtencion.ObtenerAtencion_516MF().FirstOrDefault(x => x.NroAtencion_516MF == nroAtencion);
                grillaProductosAtencion.DataSource = _bllAtencion.ObtenerProductosAtencion_516MF(atencion);
                if(grillaProductosAtencion.Rows.Count > 0)
                {
                    Grilla_516MF.Ajustar(grillaProductosAtencion);
                    UpdateIdioma_516MF();
                    grillaProductosAtencion.Visible = true;
                }
                else { grillaProductosAtencion.Visible = false; }
            }
        }
        #endregion

        #region BOTONES
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (atencion == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectAtencion"));

                var productosAtencion = _bllAtencion.ObtenerProductosAtencion_516MF(atencion);
                if (grillaProductos.SelectedRows.Count <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.productoNull"));

                p = grillaProductos.SelectedRows[0].DataBoundItem as Producto_516MF;

                cantidad = Convert.ToInt16(numericUpDown1.Value);
                if (cantidad > p.cantidadProducto_516MF) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.sinStock"));
                if (cantidad <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.cantidadNula"));

                producto = _bllAtencion.ObtenerProductosAtencion_516MF(atencion).FirstOrDefault(x => x.codProducto_516MF == p.codProducto_516MF);

                if (p == null) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.productoNull"));
                if (producto != null)
                {
                    _bllAtencion.ActualizarProductoAtencion(cantidad, producto);
                }
                else
                {
                    ProductoAtencion_516MF prod = new ProductoAtencion_516MF
                    {
                        NroAtencion_516MF = atencion.NroAtencion_516MF,
                        codProducto_516MF = p.codProducto_516MF,
                        cantidad_516MF = cantidad
                    };

                    _bllAtencion.AgregarProducto_516MF(prod);
                }

                grillaProductosAtencion.DataSource = _bllAtencion.ObtenerProductosAtencion_516MF(atencion);
                CargarGrilla();
                Grilla_516MF.Ajustar(grillaProductosAtencion);
                UpdateIdioma_516MF();
                producto = null; cantidad = 0; p = null;
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaAtenciones.SelectedRows.Count <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noHayAtencion"));
                var nroAtencion = Convert.ToInt16(grillaAtenciones.SelectedRows[0].Cells[0].Value);
                atencion = _bllAtencion.ObtenerAtencion_516MF().FirstOrDefault(x => x.NroAtencion_516MF == nroAtencion);

                if (atencion == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.noHayAtencion"));
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (atencion == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectAtencion"));
                var b = MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), "", MessageBoxIcon.Question);
                if (b == DialogResult.Yes)
                {
                    var producto = grillaProductosAtencion.SelectedRows[0].DataBoundItem as ProductoAtencion_516MF;
                    _bllAtencion.EliminarProdAtencion_516MF(producto);
                    CargarGrilla();
                    grillaProductosAtencion.DataSource = _bllAtencion.ObtenerProductosAtencion_516MF(atencion);
                    Grilla_516MF.Ajustar(grillaProductosAtencion);
                    UpdateIdioma_516MF();
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            try
            {
                if (atencion == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectAtencion"));

                if (cmbPagos.SelectedItem != null)
                {
                    string metodo = "Efectivo";
                    if (cmbPagos.SelectedIndex == 1)
                    {
                        metodo = "Tarjeta débito";
                        if (!Regex.IsMatch(txtNroTarjeta.Text, @"^\d{16}$") || !Regex.IsMatch(txtCVV.Text, @"^\d{3}$")) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.tarjetaInvalida"));
                        if (DateTime.Now > dateTimePicker1.Value) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.tarjetaVencida"));
                    }
                    decimal total = 0;
                    var productosAtencion = _bllAtencion.ObtenerProductosAtencion_516MF(atencion);
                    foreach (var item in productosAtencion)
                    {
                        var producto = _bllProductos.ObtenerProductos_516MF().FirstOrDefault(x => x.codProducto_516MF == item.codProducto_516MF);
                        total += item.cantidad_516MF * producto.precioProducto_516MF;
                    }

                    Factura_516MF factura = new Factura_516MF
                    {
                        Atencion_516MF = atencion.NroAtencion_516MF,
                        totalCobrado_516MF = total,
                        fechaCobro_516MF = DateOnly.FromDateTime(DateTime.Now),
                        metodoPago_516MF = metodo
                    };

                    grillaAtenciones.Enabled = true;
                    _bllFactura.CrearFactura_516MF(factura);
                    CargarGrilla();
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.generado"), "", MessageBoxIcon.Information);
                    grillaProductosAtencion.DataSource = null;
                }
                else
                {
                    throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.selectMetodo"));
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion

    }
}