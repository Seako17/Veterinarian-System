using Servicios_516MF.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_516MF
{
    public static class MsjNumeric_516MF
    {
        public static string numero = string.Empty;
        public static DialogResult Show()
        {
            Form form = new Form();
            Button btnAceptar = new Button();
            Button btnCancelar = new Button();
            TextBox txt = new TextBox();
            btnAceptar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button1");
            btnCancelar.Text = GestionIdioma_516MF.Get_516MF("MessageBoxForm.button2");

            txt.SetBounds(9, 20, 372, 13); txt.AutoSize = true;

            btnAceptar.SetBounds(50, 50, 100, 23);
            btnCancelar.SetBounds(180, 50, 100, 23);

            form.Controls.AddRange([btnAceptar, btnCancelar, txt]);

            btnAceptar.Click += (sender, e) =>
            {
                numero = txt.Text;
                form.DialogResult = DialogResult.Yes;
                form.Close();
            };

            btnCancelar.Click += (sender, e) =>
            {
                numero = string.Empty;
                form.DialogResult = DialogResult.No;
                form.Close();
            };

            form.AcceptButton = btnAceptar;
            form.CancelButton = btnCancelar;

            return form.ShowDialog();
        }
    }
}
