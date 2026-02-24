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

namespace GUI_516MF
{
    public partial class FormAtenciones_516MF : Form, IObserverIdioma_516MF
    {
        BLLConsulta_516MF _bllConsultas;
        BLLProducto_516MF _bllProducto;
        BLLAtencion_516MF _bllAtencion;
        Consulta_516MF consulta;
        List<ProductoAtencion_516MF> productosAtencion;
        int nroAtencion;

        #region FORMULARIO
        public FormAtenciones_516MF()
        {
            InitializeComponent();
            _bllConsultas = new BLLConsulta_516MF();
            _bllProducto = new BLLProducto_516MF();
            _bllAtencion = new BLLAtencion_516MF();
            CargarGrillas();
            Idioma_516MF.Attach_516MF(this);
            Flag(false);
            productosAtencion = new List<ProductoAtencion_516MF>();
        }
        private void CargarGrillas()
        {
            var sinAtender = from x in _bllConsultas.GetAll_516MF() where x.Atendido_516MF == false select x;
            grillaConsultas.DataSource = sinAtender.ToList();
            Grilla_516MF.Ajustar(grillaConsultas);
            grillaProductos.DataSource = _bllProducto.ObtenerProductos_516MF().Where(x=> x.precioProducto_516MF > 0 && x.cantidadProducto_516MF > 0).ToList();
            Grilla_516MF.Ajustar(grillaProductos);
        }
        public void UpdateIdioma_516MF()
        {
            int columnas = grillaConsultas.Columns.Count - 1;
            for (int i = 0; i < columnas; i++)
            {
                grillaConsultas.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormAtenciones.grillaConsultas[{i}]");
            }
            grillaConsultas.Columns[columnas].Visible = false;

            for (int i = 0; i < grillaProductos.Columns.Count; i++)
            {
                grillaProductos.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProductos.grillaProductos[{i}]");
            }
            lblCantidad.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.labels.Cantidad");
            lblObs.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.labels.Obs");
            lblDiag.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.labels.Diag");
            label1.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.labels.Consultas");
            label5.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.labels.Productos");
            btnAtender.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.buttons.Atender");
            btnGuardar.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.buttons.Guardar");
            btnAgregar.Text = GestionIdioma_516MF.Get_516MF("FormAtenciones.buttons.Agregar");
        }
        private void FormAtenciones_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void FormAtenciones_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }
        private void Flag(bool b)
        {
            btnAgregar.Visible = b;
            btnGuardar.Visible = b;
            lblCantidad.Visible = b;
            numericUpDown1.Visible = b;
            btnAtender.Enabled = !b;
        }
        private void grillaConsultas_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grillaConsultas.Rows.Count != 0 && grillaConsultas.SelectedRows[0].Index != -1)
            {
                consulta = grillaConsultas.SelectedRows[0].DataBoundItem as Consulta_516MF;

                if (consulta == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectConsulta"));

                var productos = _bllProducto.ObtenerProductos_516MF();
                List<Producto_516MF> productosFiltrados = new List<Producto_516MF>();

                switch (consulta.Motivo_516MF)
                {
                    case "Vacunación":
                        productosFiltrados = productos.Where(p => p.tipoProducto_516MF == "Vacuna").ToList();
                        break;

                    case "Control general":
                        productosFiltrados = productos.Where(p => p.tipoProducto_516MF == "Vacuna" || p.tipoProducto_516MF == "Medicamento" || p.tipoProducto_516MF == "Accesorio").ToList();
                        break;

                    case "Desparasitación":
                        productosFiltrados = productos.Where(p => p.tipoProducto_516MF == "Desparasitante").ToList();
                        break;

                    case "Síntomas extraños":
                        productosFiltrados = productos.Where(p => p.tipoProducto_516MF == "Medicamento" || p.tipoProducto_516MF == "Suero").ToList();
                        break;

                    case "Castración":
                        productosFiltrados = productos.Where(p => p.tipoProducto_516MF == "Anestesia" || p.tipoProducto_516MF == "Medicamento" ||
                            p.tipoProducto_516MF == "Material quirúrgico" || p.tipoProducto_516MF == "Accesorio").ToList();
                        break;
                }

                grillaProductos.DataSource = productosFiltrados.Where(x=> x.precioProducto_516MF > 0 && x.cantidadProducto_516MF > 0).ToList();
                Grilla_516MF.Ajustar(grillaProductos);
                UpdateIdioma_516MF();
            }
        }
        #endregion

        #region BOTONES
        private void btnAtender_Click(object sender, EventArgs e)
        {
            try
            {
                if (consulta == null) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.selectConsulta"));

                productosAtencion.Clear();
                Flag(true);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if(grillaProductos.Rows.Count > 0)
                {
                    var producto = grillaProductos.SelectedRows[0].DataBoundItem as Producto_516MF;
                    int cantidad = Convert.ToInt16(numericUpDown1.Value);

                    if (cantidad > producto.cantidadProducto_516MF) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.sinStock"));
                    if (cantidad <= 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.cantidadNula"));

                    if (productosAtencion.Any(x => x.codProducto_516MF == producto.codProducto_516MF)) throw new Exception(GestionIdioma_516MF.Get_516MF("FormCobro.errores.sameProduct"));

                    productosAtencion.Add(new ProductoAtencion_516MF
                    {
                        NroAtencion_516MF = nroAtencion,
                        codProducto_516MF = producto.codProducto_516MF,
                        cantidad_516MF = cantidad
                    });
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDiag.Text == string.Empty || txtObservaciones.Text == string.Empty) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.camposVacios"));
                Atencion_516MF atencion = new Atencion_516MF
                {
                    NroConsulta_516MF = consulta.NroConsulta_516MF,
                    Diagnostico_516MF = txtDiag.Text,
                    Observaciones_516MF = txtObservaciones.Text,
                };

                _bllAtencion.CrearAtencion_516MF(atencion, productosAtencion);
                _bllConsultas.Actualizar(consulta);
                productosAtencion.Clear();
                CargarGrillas();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.cargado"), "", MessageBoxIcon.Information);
                txtDiag.Text = string.Empty;
                txtObservaciones.Text = string.Empty;

                Flag(false);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}