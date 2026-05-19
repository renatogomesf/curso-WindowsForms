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
    public partial class F_principal : Form
    {
        public int num;

        public F_principal()
        {
            InitializeComponent();
            num = 0;
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (tb_veiculo.Text == "")
            {
                // Exibe uma mensagem de alerta informando que o usuário deve digitar um veículo antes de adicioná-lo à lista.
                MessageBox.Show("Digite um veículo para adicionar na lista");
                tb_veiculo.Focus();
                return;
            }

            tb_listaVeiculos.Text += tb_veiculo.Text + ", ";

            tb_veiculo.Clear();
            tb_veiculo.Focus();
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            tb_listaVeiculos.Clear();
            tb_veiculo.Clear();
            tb_veiculo.Focus();
        }

        private void btn_mostrar_Click(object sender, EventArgs e)
        {
            // para abrir o formulário F_veiculos, você precisa criar uma instância dele e, em seguida, chamar o método ShowDialog() para exibi-lo como uma caixa de diálogo modal.
            // "this": Refere-se à instância atual do formulário F_principal, que é passada como um argumento para o construtor de F_veiculos. Isso permite que o formulário F_veiculos tenha acesso ao formulário F_principal e possa interagir com ele, se necessário.
            F_veiculos f_veiculos = new F_veiculos(tb_listaVeiculos.Text, this);

            // ShowDialog: Exibe o formulário como uma caixa de diálogo modal, o que significa que o usuário deve interagir com ele antes de retornar ao formulário principal.
            // Show: Exibe o formulário como uma janela normal, permitindo que o usuário interaja com outros formulários enquanto ele estiver aberto.
            f_veiculos.ShowDialog();
        }

        private void F_principal_Load(object sender, EventArgs e)
        {

        }

        private void btn_valNum_Click(object sender, EventArgs e)
        {
            MessageBox.Show("O número é: " + num);
        }
    }
}
