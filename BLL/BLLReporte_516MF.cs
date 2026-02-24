using BE_516MF;
using DAL_516MF;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLReporte_516MF
    {
        DALReporte_516MF dal;
        public BLLReporte_516MF()
        {
            dal = new DALReporte_516MF();
        }
        public Dictionary<int, decimal> TotalesPorMes(int año)
        {
            var data = dal.ObtenerCompras(new DateTime(año, 1, 1), new DateTime(año, 12, 31));

            return data.GroupBy(c => c.Fecha.Month).ToDictionary(g => g.Key, g => g.Sum(x => x.Subtotal));
        }

        public List<CompraReporte> ObtenerReportePorIntervalo(DateTime desde, DateTime hasta) 
        { 
            return dal.ObtenerCompras(desde, hasta); 
        }

        public decimal TotalAnual(int año)
        {
            return TotalesPorMes(año).Values.Sum();
        }

        public Dictionary<string, decimal> TotalesPorProveedor(int año)
        {
            var data = dal.ObtenerCompras(new DateTime(año, 1, 1), new DateTime(año, 12, 31));

            return data.GroupBy(c => c.Proveedor).ToDictionary(g => g.Key, g => g.Sum(x => x.Subtotal));
        }

        public Dictionary<int, decimal> TotalesPorMesIntervalo(DateTime desde, DateTime hasta)
        {
            var data = dal.ObtenerCompras(desde, hasta);

            return data
                .GroupBy(c => c.Fecha.Month)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Subtotal));
        }

        public byte[] GenerarBarrasMensual(DateTime desde, DateTime hasta)
        {
            var gastosPorMes = TotalesPorMesIntervalo(desde, hasta)
        .OrderBy(kv => kv.Key)
        .ToList();

            if (!gastosPorMes.Any())
                return null;

            int ancho = 600;
            int alto = 350;

            using (Bitmap bmp = new Bitmap(ancho, alto))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                decimal maxGasto = gastosPorMes.Max(kv => kv.Value);
                if (maxGasto == 0) maxGasto = 1;

                float margenX = 50;
                float margenY = 50;
                float areaDibujoAncho = ancho - 2 * margenX;
                float areaDibujoAlto = alto - 2 * margenY - 50;
                float anchoBarra = areaDibujoAncho / gastosPorMes.Count / 1.5f;
                float espacioEntreBarras = (areaDibujoAncho - (anchoBarra * gastosPorMes.Count)) / (gastosPorMes.Count + 1);

                Font font = new Font("Arial", 8);

                g.DrawString(
                    $"Gasto Mensual {desde:MM/yyyy} - {hasta:MM/yyyy}",
                    new Font("Arial", 12, FontStyle.Bold),
                    Brushes.Black,
                    new PointF(150, 10)
                );

                float yBase = margenY + areaDibujoAlto;
                g.DrawLine(Pens.Black, margenX, yBase, margenX + areaDibujoAncho, yBase);
                g.DrawLine(Pens.Black, margenX, margenY, margenX, yBase);

                float currentX = margenX + espacioEntreBarras;

                foreach (var kv in gastosPorMes)
                {
                    float alturaBarra = (float)(kv.Value / maxGasto) * areaDibujoAlto;
                    float x = currentX;
                    float y = yBase - alturaBarra;

                    using (Brush brochaBarra = new SolidBrush(Color.BlueViolet))
                    {
                        g.FillRectangle(brochaBarra, x, y, anchoBarra, alturaBarra);
                        g.DrawRectangle(Pens.Black, x, y, anchoBarra, alturaBarra);
                    }

                    string nombreMes = new DateTime(desde.Year, kv.Key, 1).ToString("MMM");

                    g.DrawString(nombreMes, font, Brushes.Black, new PointF(x, yBase + 5));

                    g.DrawString(kv.Value.ToString("C0"), font, Brushes.Black, new PointF(x, y - 15));

                    currentX += anchoBarra + espacioEntreBarras;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }

        public byte[] GenerarGraficoCircularIntervalo(DateTime desde, DateTime hasta)
        {
            var compras = dal.ObtenerCompras(desde, hasta);

            if (compras == null || !compras.Any())
                return null;

            var gastosPorProveedor = compras
                .GroupBy(c => c.Proveedor)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Subtotal));

            if (gastosPorProveedor.Values.Sum() == 0)
                return null;

            int ancho = 600;
            int alto = 400;

            using (Bitmap bmp = new Bitmap(ancho, alto))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                decimal gastoTotal = gastosPorProveedor.Values.Sum();
                float anguloActual = 0;

                int x = 20;
                int y = 50;
                int diametro = 300;

                Color[] colores = {
                    Color.Red, Color.Green, Color.Blue, Color.Yellow,
                    Color.Purple, Color.Orange, Color.Cyan, Color.Magenta,
                    Color.Brown, Color.DarkGoldenrod, Color.DeepPink};

                int colorIndex = 0;
                int leyendaX = x + diametro + 25;
                int leyendaY = y + 10;
                Font font = new Font("Arial", 10);

                g.DrawString(
                    $"Gasto por Proveedor ({desde:dd/MM/yyyy} - {hasta:dd/MM/yyyy})",
                    new Font("Arial", 12, FontStyle.Bold),
                    Brushes.Black,
                    new PointF(ancho / 2 - 180, 10)
                );

                foreach (var kv in gastosPorProveedor.OrderByDescending(x => x.Value))
                {
                    float porcentaje = (float)(kv.Value / gastoTotal);
                    float angulo = porcentaje * 360f;

                    Color color = colores[colorIndex % colores.Length];

                    using (Brush brocha = new SolidBrush(color))
                    {
                        g.FillPie(brocha, x, y, diametro, diametro, anguloActual, angulo);
                        g.FillRectangle(brocha, leyendaX, leyendaY, 15, 15);
                        g.DrawRectangle(Pens.Black, leyendaX, leyendaY, 15, 15);

                        g.DrawString(
                            $"{kv.Key} - {kv.Value:C0} ({porcentaje:P1})",
                            font, Brushes.Black, new PointF(leyendaX + 20, leyendaY)
                        );
                    }

                    leyendaY += 20;
                    anguloActual += angulo;
                    colorIndex++;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }

        public byte[] GenerarGraficoBarras(int año)
        {
            var gastosPorMes = TotalesPorMes(año);

            int ancho = 600;
            int alto = 350; 
            using (Bitmap bmp = new Bitmap(ancho, alto))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                var datos = gastosPorMes.OrderBy(kv => kv.Key).ToList();
                if (!datos.Any()) return null;

                decimal maxGasto = datos.Max(kv => kv.Value);
                if (maxGasto == 0) maxGasto = 1;

                float margenX = 50;
                float margenY = 50;
                float areaDibujoAncho = ancho - 2 * margenX;
                float areaDibujoAlto = alto - 2 * margenY - 50;
                float anchoBarra = areaDibujoAncho / datos.Count / 1.5f;
                float espacioEntreBarras = (areaDibujoAncho - (anchoBarra * datos.Count)) / (datos.Count + 1);

                Font font = new Font("Arial", 8);

                g.DrawString($"Gasto Total Mensual ({año})", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new PointF(ancho / 2 - 100, 10));
                float yBase = margenY + areaDibujoAlto;
                g.DrawLine(Pens.Black, margenX, yBase, margenX + areaDibujoAncho, yBase);
                g.DrawLine(Pens.Black, margenX, margenY, margenX, yBase);

                float currentX = margenX + espacioEntreBarras;
                for (int i = 0; i < datos.Count; i++)
                {
                    var kv = datos[i];
                    float alturaBarra = (float)(kv.Value / maxGasto) * areaDibujoAlto;
                    float x = currentX;
                    float y = yBase - alturaBarra;

                    using (Brush brochaBarra = new SolidBrush(Color.BlueViolet))
                    {
                        g.FillRectangle(brochaBarra, x, y, anchoBarra, alturaBarra);
                        g.DrawRectangle(Pens.Black, x, y, anchoBarra, alturaBarra);
                    }

                    string nombreMes = new DateTime(año, kv.Key, 1).ToString("MMM");
                    g.DrawString(nombreMes, font, Brushes.Black, new PointF(x, yBase + 5));

                    g.DrawString(kv.Value.ToString("C0"), font, Brushes.Black, new PointF(x, y - 15));

                    currentX += anchoBarra + espacioEntreBarras;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }

        public byte[] GenerarGraficoCircular(int año)
        {
            var gastosPorProveedor = TotalesPorProveedor(año);
            int ancho = 600;
            int alto = 400;
            using (Bitmap bmp = new Bitmap(ancho, alto))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                decimal gastoTotal = gastosPorProveedor.Values.Sum();
                float anguloActual = 0;
                int rectanguloX = 20; 
                int rectanguloY = 50;
                int diametro = 300;

                Color[] colores = {
                    Color.Red, Color.Blue, Color.Green,
                    Color.Yellow, Color.Purple, Color.Orange,
                    Color.Cyan, Color.Magenta};

                int colorIndex = 0;
                int leyendaX = rectanguloX + diametro + 20;
                int leyendaY = rectanguloY + 10;
                Font font = new Font("Arial", 10);

                g.DrawString($"Gasto por Proveedor ({año})", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new PointF(ancho / 2 - 100, 10));

                foreach (var kv in gastosPorProveedor.OrderByDescending(x => x.Value))
                {
                    float porcentaje = (float)(kv.Value / gastoTotal);
                    float anguloBarrido = porcentaje * 360f;

                    Color color = colores[colorIndex % colores.Length];

                    using (Brush brocha = new SolidBrush(color))
                    {
                        g.FillPie(brocha, rectanguloX, rectanguloY, diametro, diametro, anguloActual, anguloBarrido);
                        g.FillRectangle(brocha, leyendaX, leyendaY, 15, 15);
                        g.DrawRectangle(Pens.Black, leyendaX, leyendaY, 15, 15);

                        g.DrawString(
                            $"{kv.Key} - {kv.Value:C0} ({porcentaje:P1})",
                            font,
                            Brushes.Black,
                            new PointF(leyendaX + 20, leyendaY)
                        );

                        leyendaY += 20;
                    }

                    anguloActual += anguloBarrido;
                    colorIndex++;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }
    }
}