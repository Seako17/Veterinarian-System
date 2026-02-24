using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_516MF
{
    public static class MessageBox_516MF
    {
        public static DialogResult Show(string mensaje, string titulo, MessageBoxIcon icono = MessageBoxIcon.Information)
        {
            Form form = new Form();
            Label label = new Label();
            PictureBox picture = new PictureBox();
            Button btnAceptar = new Button();
            Button btnCancelar = new Button();

            form.Text = titulo;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false; form.MaximizeBox = false;
            form.ShowIcon = false;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            label.Text = mensaje;
            label.Font = new Font("Segoe UI", 10);
            label.AutoSize = true;
            label.MaximumSize = new Size(400, 0);

            picture.SizeMode = PictureBoxSizeMode.StretchImage;
            picture.Size = new Size(25, 25);
            picture.Location = new Point(15, 20);

            switch (icono)
            {
                case MessageBoxIcon.Error:
                    picture.Image = SystemIcons.Error.ToBitmap();
                    break;
                case MessageBoxIcon.Warning:
                    picture.Image = SystemIcons.Warning.ToBitmap();
                    break;
                default:
                    picture.Image = SystemIcons.Information.ToBitmap();
                    break;
            }

            btnAceptar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button1");
            btnCancelar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button2");

            btnAceptar.DialogResult = DialogResult.Yes; 
            btnCancelar.DialogResult = DialogResult.No;
            label.Location = new Point(picture.Right + 10, picture.Top); 

            label.PerformLayout(); 
            
            int ancho = Math.Max(label.Right + 15, 300);
            int alturaContenido = Math.Max(picture.Bottom, label.Bottom);

            const int margenVerticalBotones = 30;
            const int alturaBotones = 30; 

            int alto = alturaContenido + margenVerticalBotones + alturaBotones + 10; 

            int yPosBotones = alturaContenido + margenVerticalBotones;

            btnAceptar.Location = new Point(ancho - btnCancelar.Width - btnAceptar.Width - 30, yPosBotones);
            btnCancelar.Location = new Point(ancho - btnCancelar.Width - 15, yPosBotones);

            if (string.IsNullOrEmpty(titulo) || titulo == "") 
            {
                 btnCancelar.Visible = false;
                 btnAceptar.Location = new Point((ancho / 2) - (btnAceptar.Width / 2), yPosBotones);
            }

            form.ClientSize = new Size(ancho, alto);

            form.Controls.AddRange([label, picture, btnAceptar, btnCancelar ]);

            form.AcceptButton = btnAceptar;
            form.CancelButton = btnCancelar;

            return form.ShowDialog();
        }
    }
}