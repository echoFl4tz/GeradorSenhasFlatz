using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeradorSenhasFlatz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtGerarSenha_Click(object sender, EventArgs e)
        {
            StringBuilder caracteres = new StringBuilder();
            int tamanho = (int)TamanhoSenha.Value;

            if (chkLetrasMinusculas.Checked)
            {
                caracteres.Append("abcdefghijklmnopqrstuvwxyz");
            }


            if (chkLetrasMaiusculas.Checked)
            {
                caracteres.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            }

            if (chkNumeros.Checked)
            {
                caracteres.Append("0123456789");
            }

            if (chkCaracteresEspeciais.Checked)
            {
                caracteres.Append("@#!$&_-");
            }

            if(caracteres.Length == 0)
            {
                MessageBox.Show("Selecione pelo menos uma opção de caractéres!");
                return;
            }

            StringBuilder senha = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i <tamanho; i++)
            {
                int index = random.Next(caracteres.Length);
                senha.Append(caracteres[index]);
            }

            txtSenha.Text = senha.ToString();
        }

        private void BTNcOPIAR_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSenha.Text))
            {
                Clipboard.SetText(txtSenha.Text);
                MessageBox.Show("Senha copiada com sucesso!");
            }
        }
    }
}
