using System.Windows.Forms;

namespace Servicios_516MF
{
    public static class Grilla_516MF
    {
        private const int ALTURA_MAXIMA = 285;
        public static void Ajustar(DataGridView grilla)
        {
            if (grilla == null) return;

            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grilla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            grilla.BorderStyle = BorderStyle.Fixed3D;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
            grilla.RowHeadersVisible = false;
            grilla.BackgroundColor = Color.White;
            grilla.BorderStyle = BorderStyle.None;

            grilla.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            int totalWidth = grilla.RowHeadersVisible ? grilla.RowHeadersWidth : 0;
            foreach (DataGridViewColumn col in grilla.Columns)
                totalWidth += col.Width;

            int totalHeight;

            if (grilla.Rows.Count <= 10)
            {
                totalHeight = grilla.ColumnHeadersHeight + (grilla.RowTemplate.Height * grilla.Rows.Count);
                grilla.ScrollBars = ScrollBars.None;
            }
            else
            {
                totalHeight = grilla.ColumnHeadersHeight + (grilla.RowTemplate.Height * 15);
                grilla.ScrollBars = ScrollBars.Vertical;
            }

            totalHeight = Math.Min(totalHeight + 5, ALTURA_MAXIMA);
            grilla.Height = totalHeight;

            grilla.Width = totalWidth + 5;
        }
    }
}