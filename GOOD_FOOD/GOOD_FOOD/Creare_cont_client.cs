using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GOOD_FOOD
{
    public partial class Creare_cont_client : Form
    {
        public Creare_cont_client()
        {
            InitializeComponent();
        }

        private void btnCreare_Click(object sender, EventArgs e)
        {
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Email invalid!");
                txtEmail.Clear();
            }
            else if (txtParola.Text != txtReparola.Text)
            {
                MessageBox.Show("Parolele nu coincid!");
            }
            else
            {
                MessageBox.Show("Cont creat!");
                this.Close();
            }
        }
    }
}
