using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula62
{
    public partial class F_veiculos : Form
    {
        public F_principal fp;

        public F_veiculos(string veiculos, F_principal f_principal)
        {
            InitializeComponent();

            tb_listaVeiculos.Text = veiculos;

            fp = f_principal;

            f_principal.num = 10;
        }

        private void F_veiculos_Load(object sender, EventArgs e)
        {

        }

        private void F_veiculos_FormClosed(object sender, FormClosedEventArgs e)
        {
            fp.tb_listaVeiculos.Text = this.tb_listaVeiculos.Text;
        }
    }
}
