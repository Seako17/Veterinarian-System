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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF.RFN2
{
    public partial class FormPago_516MF : Form, IObserverIdioma_516MF
    {
        BLLOrdenCompra_516MF bllOrden;

        #region FORM
        public FormPago_516MF()
        {
            InitializeComponent();
            bllOrden = new();
            Idioma_516MF.Attach_516MF(this);
            CargarForm();
        }
        private void CargarForm()
        {
            grillaOrden.DataSource = bllOrden.ObtenerTodos_516MF().Where(x=> x.pagado_516MF == false).ToList();
            Grilla_516MF.Ajustar(grillaOrden);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaOrden.Columns.Count; i++)
            {
                grillaOrden.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormRecepcion.grilla[{i}]");
            }

            lblNroTarjeta.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.nroTarjeta");
            lblVencimiento.Text = GestionIdioma_516MF.Get_516MF("FormCobro.labels.vencimiento");
            btnPagar.Text = GestionIdioma_516MF.Get_516MF("MDI_516MF.menuItems.pago");
        }
        private void FormPago_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        #endregion

        #region
        private void btnPagar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaOrden.Rows.Count > 0)
                {
                    var orden = grillaOrden.SelectedRows[0].DataBoundItem as OrdenCompra_516MF;

                    if (!Regex.IsMatch(txtNroTarjeta.Text, @"^\d{16}$") || !Regex.IsMatch(txtCVV.Text, @"^\d{3}$")) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.tarjetaInvalida"));
                    if (DateTime.Now > dateTimePicker1.Value) throw new Exception(GestionIdioma_516MF.Get_516MF("errores.tarjetaVencida"));

                    bllOrden.Pagar_516MF(orden);
                    CargarForm();
                    MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.pagado"), "");
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}