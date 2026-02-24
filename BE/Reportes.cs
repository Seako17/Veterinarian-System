using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using System;
using System.IO;

namespace BE_516MF
{
    public class CompraReporte
    {
        public int IdOrden { get; set; }
        public DateTime Fecha { get; set; }
        public string Proveedor { get; set; }
        public bool Recibido { get; set; }
        public bool Pagado { get; set; }

        public string CodProducto { get; set; }
        public string NombreProducto { get; set; }
        public string TipoProducto { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioAcordado { get; set; }

        public decimal Subtotal => Cantidad * PrecioAcordado;
    }


    public class ReporteAnualDocument : IDocument
    {
        private readonly int _anio;
        private readonly decimal _gastoTotalAnual;
        private readonly byte[] _graficoBarras;
        private readonly byte[] _graficoCircular;

        public ReporteAnualDocument(int anio, decimal gastoTotalAnual, byte[] graficoBarras, byte[] graficoCircular)
        {
            _anio = anio;
            _gastoTotalAnual = gastoTotalAnual;
            _graficoBarras = graficoBarras;
            _graficoCircular = graficoCircular;
        }

        public DocumentMetadata GetMetadata() => new DocumentMetadata { Title = $"Reporte Anual {_anio}" };

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);

                page.Header().Text($"Reporte Anual de Compras - {_anio}")
                    .FontSize(22)
                    .Bold()
                    .AlignCenter();

                page.Content().Column(col =>
                {
                    col.Spacing(20);

                    col.Item().Text($"Gasto Total Anual: {_gastoTotalAnual:C}")
                        .FontSize(16)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    if (_graficoBarras != null)
                    {
                        col.Item().Text("Gasto por Mes").Bold().FontSize(14);
                        col.Item().Image(_graficoBarras);
                    }

                    if (_graficoCircular != null)
                    {
                        col.Item().Text("Gasto por Proveedor").Bold().FontSize(14);
                        col.Item().Image(_graficoCircular);
                    }
                });
            });
        }
    }

    public class ReporteIntervaloDocument : IDocument
    {
        private readonly DateTime _desde;
        private readonly DateTime _hasta;
        private readonly decimal _gastoTotal;
        private readonly Dictionary<string, decimal> _gastosPorProveedor;
        private readonly byte[] _imgCircularData;
        private readonly byte[] _imgBarrasData;

        public ReporteIntervaloDocument(DateTime desde, DateTime hasta, decimal gastoTotal, Dictionary<string, decimal> gastosPorProveedor, byte[] imgCircularData, byte[] imgBarrasData)
        {
            _desde = desde;
            _hasta = hasta;
            _gastoTotal = gastoTotal;
            _gastosPorProveedor = gastosPorProveedor;
            _imgCircularData = imgCircularData;
            _imgBarrasData = imgBarrasData;
        }

        public DocumentMetadata GetMetadata() => new DocumentMetadata { Title = $"Reporte Intervalo {_desde:dd/MM} - {_hasta:dd/MM}" };

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);

                page.Header().Text($"Reporte de Compras por Intervalo: {_desde.ToShortDateString()} al {_hasta.ToShortDateString()}")
                    .FontSize(18)
                    .Bold()
                    .AlignCenter();

                page.Content().Column(col =>
                {
                    col.Spacing(20);

                    col.Item().Text($"Gasto Total en el Período: {_gastoTotal:C}")
                        .FontSize(16)
                        .Bold()
                        .FontColor(Colors.Red.Medium);

                    // GRÁFICO CIRCULAR
                    if (_imgCircularData != null && _gastosPorProveedor.Any())
                    {
                        col.Item().Text("Gasto por Proveedor").Bold().FontSize(14);
                        // Se mantiene el FIX de tamaño
                        col.Item().Height(400).Width(400).Image(_imgCircularData);
                        col.Item().Component(new ProveedorTableComponent(_gastosPorProveedor));
                    }

                    if (_imgBarrasData != null)
                    {
                        col.Item().Text("Gasto por Mes (Intervalo)").Bold().FontSize(14);
                        col.Item().Image(_imgBarrasData).FitWidth();
                    }
                });
            });
        }
    }

    public class ProveedorTableComponent : IComponent
    {
        private readonly Dictionary<string, decimal> _gastosPorProveedor;

        public ProveedorTableComponent(Dictionary<string, decimal> gastosPorProveedor)
        {
            _gastosPorProveedor = gastosPorProveedor;
        }

        public void Compose(IContainer container)
        {
            container.PaddingVertical(10).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Padding(5).Text("Proveedor").SemiBold().FontSize(10);
                    header.Cell().Padding(5).Text("Gasto Total").SemiBold().FontSize(10).AlignRight();
                    header.Cell().Padding(5).Text("Porcentaje").SemiBold().FontSize(10).AlignCenter();
                });

                decimal total = _gastosPorProveedor.Values.Sum();

                foreach (var kv in _gastosPorProveedor.OrderByDescending(x => x.Value))
                {
                    string porcentaje = (total > 0) ? (kv.Value / total).ToString("P1") : "N/A";
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(kv.Key).FontSize(9);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(kv.Value.ToString("C2")).FontSize(9).AlignRight();
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(porcentaje).FontSize(9).AlignCenter();
                }
            });
        }
    }
}