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

namespace GUI_516MF.RFN2
{
    public partial class FormFacturaCompras_516MF : Form, IObserverIdioma_516MF
    {
        BLLFactura_516MF bllFactura; 
        public FormFacturaCompras_516MF()
        {
            InitializeComponent();
            bllFactura = new BLLFactura_516MF();
            Idioma_516MF.Attach_516MF(this);
            Cargar();
        }
        private void Cargar()
        {
            dataGridView1.DataSource = bllFactura.ObtenerFacturasC_516MF();
            Grilla_516MF.Ajustar(dataGridView1);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormFacturas.grillaFacturaC[{i}]");
            }
        }
        private void FormFacturaCompras_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var factura = dataGridView1.SelectedRows[0].DataBoundItem as FacturaCompra_516MF;

                string nombreArchivo = $"FacturaCompra_{factura.nroFactura_516MF}_516MF.pdf";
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
                    throw new Exception();
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void GenerarPDF_516MF(FacturaCompra_516MF factura)
        {
            string nombreArchivo = $"FacturaCompra_{factura.nroFactura_516MF}_516MF.pdf";
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), nombreArchivo);

            Document doc = new Document(PageSize.A4);
            PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
            doc.Open();

            var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
            var titulo = new Paragraph("Factura", fontTitulo);
            titulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(titulo);
            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph($"Factura N°: {factura.nroFactura_516MF}"));
            doc.Add(new Paragraph($"Fecha: {factura.fecha_516MF}"));

            BLLOrdenCompra_516MF bllOrden = new BLLOrdenCompra_516MF();
            BLLProveedor_516MF bllProveedor = new BLLProveedor_516MF();

            var orden = bllOrden.ObtenerTodos_516MF().FirstOrDefault(x => x.id_516MF == factura.nroOrden_516MF);
            var prov = bllProveedor.ObtenerProveedores().FirstOrDefault(x => x.CUIT_516MF == orden.proveedor_516MF);

            doc.Add(new Paragraph($"Proveedor: {prov.razonSocial_516MF}"));
            doc.Add(new Paragraph($"CUIT: {prov.CUIT_516MF}"));
            doc.Add(new Paragraph(" "));

            var productos = bllOrden.Prod_Orden_516MF(orden);

            PdfPTable tabla = new PdfPTable(4);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 40, 20, 20, 20 });

            tabla.AddCell("Producto");
            tabla.AddCell("Cantidad");
            tabla.AddCell("Precio Unitario");
            tabla.AddCell("Subtotal");

            foreach (var p in productos)
            {
                tabla.AddCell(p.codProducto_516MF);
                tabla.AddCell(p.cantidad_516MF.ToString());
                tabla.AddCell(p.precio_516MF.ToString());
                tabla.AddCell((p.precio_516MF * p.cantidad_516MF).ToString());
            }

            doc.Add(tabla);

            doc.Add(new Paragraph(" "));
            var fontTotal = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            doc.Add(new Paragraph($"TOTAL: {factura.total_516MF.ToString()}", fontTotal));

            doc.Close();
        }
    }
}
