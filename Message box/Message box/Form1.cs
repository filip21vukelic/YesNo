using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Message_box
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void messagebutton_Click(object sender, EventArgs e)
        {
            DialogResult rez = MessageBox.Show("\"Odaberite Yes/ No / Cancel", "Naslovna linija dijaloga za poruke", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);

                switch (rez) {
                case DialogResult.Yes:
                    TextBoxRezultat.Text = "Izabrali ste dugme Yes";
                    break;
                case DialogResult.No:
                    TextBoxRezultat.Text = "Izabrali ste dugme No";
                    break;
                    case DialogResult.Cancel:
                 TextBoxRezultat.Text = "Izabrali ste dugme Cancel";
                    break;
            }
    }
}
