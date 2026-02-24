using BE_516MF;
using BLL_516MF;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF
{
    public partial class FormFacturas_516MF : Form, IObserverIdioma_516MF
    {
        BLLFactura_516MF _bllFacturas;

        #region Formulario
        public FormFacturas_516MF()
        {
            InitializeComponent();
            _bllFacturas = new BLLFactura_516MF();
            CargarGrillas();
            Idioma_516MF.Attach_516MF(this);
            UpdateIdioma_516MF();
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaFacturas.Columns.Count; i++)
            {
                grillaFacturas.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormFacturas.grillaFacturas[{i}]");
            }
            grillaFacturas.AutoSize = true;
            grillaFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grillaFacturas.AutoResizeColumns();
        }
        private void CargarGrillas()
        {
            grillaFacturas.DataSource = _bllFacturas.ObtenerFacturas_516MF();
            Grilla_516MF.Ajustar(grillaFacturas);
        }
        private void FormFacturas_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        private void FormFacturas_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void grillaFacturas_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var factura = grillaFacturas.SelectedRows[0].DataBoundItem as Factura_516MF;

                string nombreArchivo = $"Factura_{factura.NroFactura_516MF}_516MF.pdf";
                string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), nombreArchivo);
                GenerarPDF_516MF(factura);

                if (File.Exists(ruta))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = ruta,
                        UseShellExecute = true
                    });

                    Task.Run(async () =>
                    {
                        await Task.Delay(5000);
                        try
                        {
                            if (File.Exists(ruta)) File.Delete(ruta);
                        }
                        catch
                        {
                        }
                    });
                }
                else
                {
                    MessageBox_516MF.Show("No se pudo generar el archivo PDF.", "Error", MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void GenerarPDF_516MF(Factura_516MF factura)
        {
            string nombreArchivo = $"Factura_{factura.NroFactura_516MF}_516MF.pdf";
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), nombreArchivo);

            Document doc = new Document(PageSize.A4);
            PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
            doc.Open();

            var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
            var titulo = new Paragraph("Factura", fontTitulo);
            titulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(titulo);
            doc.Add(new Paragraph(" ")); 

            doc.Add(new Paragraph($"Factura N°: {factura.NroFactura_516MF}"));
            doc.Add(new Paragraph($"Fecha: {factura.fechaCobro_516MF}"));

            BLLAtencion_516MF bllAtencion = new BLLAtencion_516MF();
            BLLConsulta_516MF bLLConsulta_516MF = new BLLConsulta_516MF();
            BLLCliente_516MF bllCliente = new BLLCliente_516MF();
            BLLProducto_516MF bllProducto = new BLLProducto_516MF();

            var atencion = bllAtencion.ObtenerAtencion_516MF().FirstOrDefault(x => x.NroAtencion_516MF == factura.Atencion_516MF);
            var consulta = bLLConsulta_516MF.GetAll_516MF().FirstOrDefault(x => x.NroConsulta_516MF == atencion.NroConsulta_516MF);
            var cliente = bllCliente.ObtenerClientes_516MF().FirstOrDefault(x => x.DNI_516MF == consulta.Cliente_516MF);

            doc.Add(new Paragraph($"Cliente: {cliente}"));
            doc.Add(new Paragraph($"CUIT: {cliente.DNI_516MF}"));
            doc.Add(new Paragraph(" "));

            var productosAtencion = bllAtencion.ObtenerProductosAtencion_516MF(atencion);
            var todosLosProductos = bllProducto.ObtenerProductos_516MF();

            PdfPTable tabla = new PdfPTable(4);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 40, 20, 20, 20 });

            tabla.AddCell("Producto");
            tabla.AddCell("Cantidad");
            tabla.AddCell("Precio Unitario");
            tabla.AddCell("Subtotal");

            foreach (var pa in productosAtencion)
            {
                var producto = todosLosProductos.FirstOrDefault(x => x.codProducto_516MF == pa.codProducto_516MF);

                tabla.AddCell(producto.nombreProducto_516MF);
                tabla.AddCell(pa.cantidad_516MF.ToString());
                tabla.AddCell(producto.precioProducto_516MF.ToString());
                tabla.AddCell((producto.precioProducto_516MF * pa.cantidad_516MF).ToString());
            }

            doc.Add(tabla);

            doc.Add(new Paragraph(" "));
            var fontTotal = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            doc.Add(new Paragraph($"TOTAL: {factura.totalCobrado_516MF.ToString()}", fontTotal));

            doc.Close();
        }
        #endregion
    }
}