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
    public partial class FormProveedor_516MF : Form, IObserverIdioma_516MF
    {
        BLLSerialize_516MF _bllSerial = new BLLSerialize_516MF();
        BLLProveedor_516MF bllProveedor_516MF = new BLLProveedor_516MF();

        #region FORM
        public FormProveedor_516MF()
        {
            InitializeComponent();
            CargarGrilla_516MF();
            Idioma_516MF.Attach_516MF(this);
        }
        private void CargarGrilla_516MF()
        {
            grillaProveedor.DataSource = bllProveedor_516MF.ObtenerProveedores().Where(x=> x.activo_516MF == true).ToList();
            grillaProveedor.Columns[grillaProveedor.ColumnCount-1].Visible = false;
            Grilla_516MF.Ajustar(grillaProveedor);
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < grillaProveedor.ColumnCount-1; i++)
            {
                grillaProveedor.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormProveedores.grilla[{i}]");
            }
            btnAdd.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.buttons[{0}]");
            btnElim.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.buttons[{1}]");
            btnSerial.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.buttons[{3}]");
            btnDeserial.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.buttons[{4}]");
            btnActualiza.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.buttons[{6}]");

            label1.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.labels[{0}]");
            label2.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.labels[{1}]");
            label3.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.labels[{2}]");
            label4.Text = GestionIdioma_516MF.Get_516MF($"FormProveedores.labels[{3}]");
        }
        #endregion

        #region Eventos
        private void FormProveedor_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
            txtCUIT.ForeColor = Color.Gray;
            txtCUIT.Text = "Ej: 22-22222222-2";
        }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtCUIT.Text == "Ej: 22-22222222-2")
            {
                txtCUIT.Text = "";
                txtCUIT.ForeColor = Color.Black;
            }
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCUIT.Text))
            {
                txtCUIT.Text = "Ej: 22-22222222-2";
                txtCUIT.ForeColor = Color.Gray;
            }
        }
        #endregion

        #region Botones
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCUIT.Text) || txtCUIT.Text == "Ej: 22-22222222-2") throw new Exception("Error");
                if (!Regex.IsMatch(txtCUIT.Text, @"^\d{2}-\d{8}-\d{1}")) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProveedores.errores.cuit"));
                if (txtEmail.Text == string.Empty || txtRznSoc.Text == string.Empty || txtTel.Text == string.Empty) throw new Exception("Error");
                var telefono = txtTel.Text;

                bllProveedor_516MF.CargarProveedor_516MF(txtCUIT.Text, txtRznSoc.Text, telefono, txtEmail.Text);
                CargarGrilla_516MF();
                MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("msjs.generado"), "", MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnElim_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaProveedor.Rows.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProveedores.errores.noProv"));
                var proveedor = grillaProveedor.SelectedRows[0].DataBoundItem as Proveedor_516MF;

                var b = MessageBox_516MF.Show(GestionIdioma_516MF.Get_516MF("MessageBoxForm.Confirmar"), "");
                if (b == DialogResult.Yes)
                {
                    bllProveedor_516MF.EliminarProveedor_516MF(proveedor);
                    CargarGrilla_516MF();
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnSerial_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaProveedor.Rows.Count == 0) throw new Exception(GestionIdioma_516MF.Get_516MF("FormProveedores.errores.serial"));
                List<Proveedor_516MF> proveedores = new List<Proveedor_516MF>();

                foreach (DataGridViewRow row in grillaProveedor.Rows)
                {
                    if (row.DataBoundItem is Proveedor_516MF proveedor)
                    {
                        proveedores.Add(proveedor);
                    }
                }

                using (SaveFileDialog saveFile = new SaveFileDialog())
                {
                    saveFile.Filter = $"XML Files|*.xml";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        _bllSerial.Serializar_516MF(proveedores, saveFile.FileName);

                        MessageBox_516MF.Show($"{GestionIdioma_516MF.Get_516MF("FormProveedores.errores.guardado")}: {saveFile.FileName}", "", MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnDeserial_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "XML Files|*.xml";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        grillaProveedor.DataSource = null;
                        grillaProveedor.DataSource = _bllSerial.Deserializar_516MF(openFileDialog.FileName);
                    }
                    listBox1.Items.Clear();
                    foreach (var linea in File.ReadAllLines(openFileDialog.FileName))
                    {
                        listBox1.Items.Add(linea);
                    }
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void btnActualiza_Click(object sender, EventArgs e)
        {
            CargarGrilla_516MF();
            listBox1.Items.Clear();
        }

        #endregion
    }
}