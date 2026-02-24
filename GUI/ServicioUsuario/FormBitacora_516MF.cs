using BE_516MF;
using BLL;
using BLL_516MF;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Servicios_516MF;
using Servicios_516MF.Observer;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace GUI_516MF.ServicioUsuario
{
    public partial class FormBitacora_516MF : Form, IObserverIdioma_516MF
    {
        BLLEvento_516MF bllEvento_516MF = new BLLEvento_516MF(); BLLUsuario_516MF bllUsuario_516MF = new BLLUsuario_516MF();

        #region FORM
        public FormBitacora_516MF()
        {
            InitializeComponent();
            Idioma_516MF.Attach_516MF(this);
            CargarGrilla();
            foreach (var x in bllUsuario_516MF.GetAll())
            {
                cmBoxUser.Items.Add(x.Username_516MF);
            }
        }
        public void UpdateIdioma_516MF()
        {
            for (int i = 0; i < 6; i++)
            {
                grillaBitacora.Columns[i].HeaderText = GestionIdioma_516MF.Get_516MF($"FormBitacora.grilla[{i}]");
            }
            cmboxModulo.Items.Clear(); cmboxEvento.Items.Clear();
            for (int i = 0; i < 6; i++)
            {
                cmboxModulo.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.cmbBoxModulo[{i}]"));
            }
            lblDNI.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.DNI");
            lblNombre.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Nombre");
            lblModulo.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Modulo");
            lblEvento.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Evento");
            lblFin.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Fin");
            lblInicio.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Inicio");
            lblCritical.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.labels.Criticidad");
            lblUsuario.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.grilla[1]");
            /////////////////////////////////////////////////////////////////////////////
            btnAplicar.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.Buttons.Aplicar");
            btnLimpiar.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.Buttons.Limpiar");
            button1.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.Buttons.imprimit");
            checkBox1.Text = GestionIdioma_516MF.Get_516MF("FormBitacora.Buttons.checkBox");
        }
        private void FormBitacora_516MF_FormClosed(object sender, FormClosedEventArgs e)
        {
            Idioma_516MF.Detach_516MF(this);
        }
        private void CargarGrilla()
        {
            var linq = from x in bllEvento_516MF.ObtenerTodos_516MF()
                       where x.fecha_516MF >= DateTime.Now.AddDays(-3)
                       select new
                       {
                           Codigo = x.idEvento_516MF,
                           Usuario = x.user_516MF,
                           Fecha = x.fecha_516MF,
                           Modulo = x.modulo_516MF,
                           Evento = x.evento_516MF,
                           Criticidad = x.criticidad_516MF
                       };

            grillaBitacora.DataSource = linq.ToList();
            if (grillaBitacora.Rows.Count > 0)
            {
                grillaBitacora.Rows[0].Selected = true;
                var evento = bllEvento_516MF.ObtenerTodos_516MF().FirstOrDefault(x => x.idEvento_516MF == grillaBitacora.SelectedRows[0].Cells[0].Value.ToString());

                var user = bllUsuario_516MF.GetAll().FirstOrDefault(x => x.Username_516MF == evento.user_516MF);
                txtNombre.Text = user.Nombre_516MF + " " + user.Apellido_516MF;
                txtDNI.Text = user.DNI_516MF;
                txtNombre.BackColor = Color.Orange;
                txtDNI.BackColor = Color.Orange;
            }

            Grilla_516MF.Ajustar(grillaBitacora);
        }
        private void grillaBitacora_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (grillaBitacora.SelectedRows[0].Index == -1) throw new Exception("Error");

                var evento = bllEvento_516MF.ObtenerTodos_516MF().FirstOrDefault(x => x.idEvento_516MF == grillaBitacora.SelectedRows[0].Cells[0].Value.ToString());

                var user = bllUsuario_516MF.GetAll().FirstOrDefault(x => x.Username_516MF == evento.user_516MF);
                txtNombre.Text = user.Nombre_516MF + " " + user.Apellido_516MF;
                txtDNI.Text = user.DNI_516MF;
                txtNombre.BackColor = Color.Orange;
                txtDNI.BackColor = Color.Orange;
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        private void FormBitacora_516MF_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(this.MdiParent.ClientSize.Width, this.MdiParent.ClientSize.Height);
        }
        private void cmbBoxModulo_CambioItem(object sender, EventArgs e)
        {
            cmboxEvento.Items.Clear();
            switch (cmboxModulo.SelectedIndex)
            {
                case 0:
                    for (int i = 0; i < 4; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Usuario[{i}]"));
                    }
                    break;
                case 1:
                    for (int i = 0; i < 4; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Maestros[{i}]"));
                    }
                    break;
                case 2:
                    for (int i = 0; i < 2; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Atencion[{i}]"));
                    }
                    break;
                case 3:
                    for (int i = 0; i < 2; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Ventas[{i}]"));
                    }
                    break;
                case 4:
                    for (int i = 0; i < 4; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Perfiles[{i}]"));
                    }
                    break;
                case 5:
                    for (int i = 0; i < 3; i++)
                    {
                        cmboxEvento.Items.Add(GestionIdioma_516MF.Get_516MF($"FormBitacora.Evento.Compras[{i}]"));
                    }
                    break;
            }
        }
        #endregion

        #region Funciones
        private void Consulta(string evento, string modulo, string usuario, int criticidad)
        {
            var eventos = bllEvento_516MF.ObtenerTodos_516MF();
            var query = eventos.Where(x => x.modulo_516MF.StartsWith(modulo) && x.evento_516MF.StartsWith(evento) && x.user_516MF.StartsWith(usuario));

            if (criticidad > 0) query = query.Where(x => x.criticidad_516MF == criticidad);

            if(checkBox1.Checked) query = query.Where(x => x.fecha_516MF.Date >= dateInicio.Value.Date && x.fecha_516MF.Date <= dateFin.Value.Date);

            var resultado = query.Select(x => new
            {
                Codigo = x.idEvento_516MF,
                Usuario = x.user_516MF,
                Fecha = x.fecha_516MF,
                Modulo = x.modulo_516MF,
                Evento = x.evento_516MF,
                Criticidad = x.criticidad_516MF
            }).ToList();

            if (resultado.Count == 0)
            {
                throw new Exception(GestionIdioma_516MF.Get_516MF("FormBitacora.sinEvento"));
            }
            
            grillaBitacora.DataSource = resultado;
            if (grillaBitacora.Rows.Count > 0)
            {
                grillaBitacora.Rows[0].Selected = true;
                var e = bllEvento_516MF.ObtenerTodos_516MF().FirstOrDefault(x => x.idEvento_516MF == grillaBitacora.SelectedRows[0].Cells[0].Value.ToString());

                var user = bllUsuario_516MF.GetAll().FirstOrDefault(x => x.Username_516MF == e.user_516MF);
                txtNombre.Text = user.Nombre_516MF + " " + user.Apellido_516MF;
                txtDNI.Text = user.DNI_516MF;
                txtNombre.BackColor = Color.Orange;
                txtDNI.BackColor = Color.Orange;
            }
            Grilla_516MF.Ajustar(grillaBitacora);
        }
        #endregion

        #region BOTONES
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                string modulo = string.Empty;
                string evento = string.Empty;
                switch (cmboxModulo.SelectedIndex)
                {
                    case 0:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Login"; break;
                            case 1: evento = "Logout"; break;
                            case 2: evento = "Crear"; break;
                            case 3: evento = "Modificar"; break;
                        }
                        modulo = "Usuarios";
                        break;
                    case 1:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Cargar cliente"; break;
                            case 1: evento = "Registrar proveedor"; break;
                            case 2: evento = "Cargar producto"; break;
                            case 3: evento = "Cargar mascota"; break;
                        }
                        modulo = "Maestros";
                        break;
                    case 2:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Generar consulta"; break;
                            case 1: evento = "Atender"; break;
                        }
                        modulo = "Atenciones";
                        break;
                    case 3:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Cobrar"; break;
                            case 1: evento = "Generar factura"; break;
                        }
                        modulo = "Ventas";
                        break;
                    case 4:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Crear perfil"; break;
                            case 1: evento = "Crear familia"; break;
                            case 2: evento = "Eliminar perfil"; break;
                            case 3: evento = "Eliminar familia"; break;
                        }
                        modulo = "Perfiles";
                        break;
                    case 5:
                        switch (cmboxEvento.SelectedIndex)
                        {
                            case 0: evento = "Generar orden compra"; break;
                            case 1: evento = "Registrar recepción"; break;
                            case 2: evento = "Pagar orden de compra"; break;
                        }
                        modulo = "Compras";
                        break;
                }
                var usuario = cmBoxUser.Text;

                if (comboBox1.Text == string.Empty)
                {
                    Consulta(evento, modulo, usuario, 0);
                }
                else
                {
                    Consulta(evento, modulo, usuario, int.Parse(comboBox1.Text));
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Warning); CargarGrilla(); }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
            cmboxEvento.SelectedIndex = -1;
            cmboxModulo.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            cmBoxUser.SelectedIndex = -1;
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if (grillaBitacora.Rows.Count < 0) throw new Exception(GestionIdioma_516MF.Get_516MF("error.vacio"));

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF (.pdf)|.pdf",
                    FileName = "AuditoriaEventos.pdf"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string ruta = saveFileDialog.FileName;

                    using (FileStream stream = new FileStream(saveFileDialog.FileName, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 20f, 20f);
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        Paragraph titulo = new Paragraph($"{GestionIdioma_516MF.Get_516MF("FormBitacora.labels.reporte")}\n\n",
                            new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD));
                        titulo.Alignment = Element.ALIGN_CENTER;
                        pdfDoc.Add(titulo);

                        PdfPTable pdfTable = new PdfPTable(grillaBitacora.Columns.Count);
                        pdfTable.WidthPercentage = 100;

                        foreach (DataGridViewColumn column in grillaBitacora.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText))
                            {
                                BackgroundColor = BaseColor.LIGHT_GRAY
                            };
                            pdfTable.AddCell(cell);
                        }

                        foreach (DataGridViewRow row in grillaBitacora.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    pdfTable.AddCell(cell.Value?.ToString() ?? "");
                                }
                            }
                        }

                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();
                        stream.Close();
                    }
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
                                if (File.Exists(ruta))
                                    File.Delete(ruta);
                            }
                            catch { }
                        });
                    }
                }
            }
            catch (Exception ex) { MessageBox_516MF.Show(ex.Message, "Error", MessageBoxIcon.Error); }
        }
        #endregion
    }
}