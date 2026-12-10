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
    public partial class Start : Form
    {
        public Start()
        {
            InitializeComponent();
        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            Creare_cont_client f = new Creare_cont_client();
            f.ShowDialog();
        }

        private void btnAutentificare_Click(object sender, EventArgs e)
        {
            Autentificare_client f = new Autentificare_client();
            f.ShowDialog();
        }
    }
}
