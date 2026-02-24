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
    public partial class FormRecepcion_516MF : Form, IObserverIdioma_516MF
    {
        BLLOrdenCompra_516MF bllOrden;

        #region FORM
        public FormRecepcion_516MF()
        {
            InitializeComponent();
            bllOrden = new BLLOrdenCompra_516MF();
            Idioma_516MF.Attach_516MF(this);
            CargarForm();
        }
        private void CargarForm()
        {
            grillaPedidos.DataSource = bllOrden.ObtenerTodos_516MF().Where(x=> x.pagado_516MF == true && x.recibido_516MF == false).ToList();
            Grilla_516MF.Ajustar(grillaPedidos);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaPedidos.Columns.Count; i++)
            {
                grillaPedidos.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormRecepcion.grilla[{i}]");
            }
            btnRecibir.Text = GestionIdioma_516MF.Get_516MF("FormRecepcion.boton");
        }
        private void FormRecepcion_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        #endregion

        #region Botones
        private void btnRecibir_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaPedidos.SelectedRows.Count == 0 || grillaPedidos.SelectedRows[0].Index == -1) throw new Exception(GestionIdioma_516MF.Get_516MF("FormRecepcion.error"));
                var pedido = grillaPedidos.SelectedRows[0].DataBoundItem as OrdenCompra_516MF;
                bllOrden.Recibir_516MF(pedido);
                CargarForm();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.recibido"), "", MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}