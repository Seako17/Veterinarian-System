using BLL_516MF;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Drawing;
using System.IO;
using Servicios_516MF.Observer;
using BE_516MF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF.ServicioUsuario
{
    public partial class Dashboard : Form, IObserverIdioma_516MF
    {
        BLLReporte_516MF bllReporte;
        private string ultimaRutaPDF = string.Empty;
        public Dashboard()
        {
            InitializeComponent();
            bllReporte = new BLLReporte_516MF();
            Idioma_516MF.Attach_516MF(this);
        }

        public void UpdateIdioma_516MF()
        {
            btnAño.Text = GestionIdioma_516MF.Get_516MF("FormReporte.btn[0]");
            btnIntervalo.Text = GestionIdioma_516MF.Get_516MF("FormReporte.btn[1]");
            btnAbrir.Text = GestionIdioma_516MF.Get_516MF("FormReporte.btn[2]");
            Inicio.Text = GestionIdioma_516MF.Get_516MF("FormReporte.label[0]");
            Fin.Text = GestionIdioma_516MF.Get_516MF("FormReporte.label[1]");
        }

        private void GenerarPDFAnual(string rutaCompleta, int anio, decimal gastoTotalAnual, byte[] imgBarrasData, byte[] imgCircularData)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var doc = new ReporteAnualDocument(
                anio,
                gastoTotalAnual,
                imgBarrasData,
                imgCircularData
            );

            doc.GeneratePdf(rutaCompleta);
        }

        private void btnAño_Click(object sender, EventArgs e)
        {
            try
            {
                int anio = DateTime.Now.Year;

                decimal gastoTotalAnual = bllReporte.TotalAnual(anio);

                byte[] imgBarrasData = bllReporte.GenerarGraficoBarras(anio);
                byte[] imgCircularData = bllReporte.GenerarGraficoCircular(anio);

                string nombreArchivo = $"Reporte_Anual_{anio}.pdf";
                string rutaDirectorio = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string rutaCompleta = System.IO.Path.Combine(rutaDirectorio, nombreArchivo);

                GenerarPDFAnual(
                    rutaCompleta,
                    anio,
                    gastoTotalAnual,
                    imgBarrasData,
                    imgCircularData
                );

                ultimaRutaPDF = rutaCompleta;
                MessageBox.Show($"Reporte anual generado con éxito en: {rutaCompleta}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte anual: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Seleccionar archivo PDF";
                    ofd.Filter = "Archivos PDF (*.pdf)|*.pdf";
                    ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string ruta = ofd.FileName;

                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                        {
                            FileName = ruta,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el archivo PDF: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new System.Drawing.Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);

            System.Globalization.CultureInfo cultura = new System.Globalization.CultureInfo("es-AR");
            System.Threading.Thread.CurrentThread.CurrentCulture = cultura;
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultura;
        }

        private void btnIntervalo_Click(object sender, EventArgs e)
        {
            try
            {
                var desde = dateTimePicker1.Value;
                var hasta = dateTimePicker2.Value;
                if (hasta < desde) throw new Exception(GestionIdioma_516MF.Get_516MF("Error"));

                var listaCompras = bllReporte.ObtenerReportePorIntervalo(desde, hasta);

                if (listaCompras == null || !listaCompras.Any())
                {
                    MessageBox.Show("No existen compras dentro del intervalo seleccionado.",
                        "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal totalPeriodo = listaCompras.Sum(x => x.Subtotal);

                var gastosPorProveedor = listaCompras
                    .GroupBy(x => x.Proveedor)
                    .ToDictionary(g => g.Key, g => g.Sum(i => i.Subtotal));

                byte[] imgBarrasIntervalo = bllReporte.GenerarBarrasMensual(desde, hasta);
                byte[] imgCircularIntervalo = bllReporte.GenerarGraficoCircularIntervalo(desde, hasta);

                string nombreArchivo = $"ReporteIntervalo_{desde:dd-MM-yyyy}_a_{hasta:dd-MM-yyyy}.pdf";
                string rutaDirectorio = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string rutaCompleta = Path.Combine(rutaDirectorio, nombreArchivo);

                QuestPDF.Settings.License = LicenseType.Community;

                var doc = new ReporteIntervaloDocument(
                    desde,
                    hasta,
                    totalPeriodo,
                    gastosPorProveedor,
                    imgCircularIntervalo,
                    imgBarrasIntervalo
                );

                doc.GeneratePdf(rutaCompleta);

                ultimaRutaPDF = rutaCompleta;

                MessageBox.Show($"Reporte generado con éxito en:\n{rutaCompleta}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error);
            }
        }
    }
}
