using System;
using System.Windows.Forms;

namespace Bomdia
{
    public partial class Form1 : Form
    {
        private int proximoCodigo = 1;

        public Form1()
        {
            InitializeComponent();

            // Garante que o botão Limpar e o campo Custo funcionem mesmo sem mexer no Designer
            btnLimpar.Click += btnLimpar_Click;
            numericUpDown5.ValueChanged += numericUpDown5_ValueChanged;

            PrepararTela();
        }

        private void PrepararTela()
        {
            textBox2.Text = proximoCodigo.ToString("D3");
            textBox2.ReadOnly = true;
            textBox1.ReadOnly = true;
            textBox1.Text = "0,00";

            if (comboBox2.Items.Count == 0)
                comboBox2.Items.AddRange(new object[] { "Bebidas", "Alimentos", "Limpeza", "Outros" });

            if (comboBox3.Items.Count <= 1)
                comboBox3.Items.AddRange(new object[] { "Fornecedor Padrão", "Distribuidora Central" });

            chkAtivo.Checked = true;
            dateTimePicker1.Value = DateTime.Now;
            textBox3.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PrepararTela();
        }

        // 1. CÁLCULO AUTOMÁTICO DA MARGEM (Custo e Venda)
        private void CalcularMargem()
        {
            decimal custo = numericUpDown5.Value;
            decimal venda = numericUpDown2.Value;
            decimal margem = venda - custo;

            textBox1.Text = margem.ToString("N2");
        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {
            CalcularMargem();
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            CalcularMargem();
        }

        // 2. BOTÃO SALVAR (COM VALIDAÇÕES SIMPLES)
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Preencha o Nome do Produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (numericUpDown2.Value < numericUpDown5.Value)
            {
                MessageBox.Show("O Preço de Venda não pode ser menor que o Preço de Custo.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown2.Focus();
                return;
            }

            if (numericUpDown4.Value > numericUpDown6.Value)
            {
                MessageBox.Show("O Estoque Mínimo não pode ser maior que o Estoque Inicial.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown4.Focus();
                return;
            }

            MessageBox.Show(
                $"Produto '{textBox3.Text}' salvo com sucesso!\nCódigo: {textBox2.Text}\nMargem: R$ {textBox1.Text}",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            proximoCodigo++;
            LimparCampos();
        }

        // 3. BOTÃO LIMPAR (RESTAURA VALORES PADRÃO E FOCA NO NOME)
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            textBox2.Text = proximoCodigo.ToString("D3");
            textBox3.Clear();
            textBox4.Clear();

            comboBox2.SelectedIndex = -1;
            comboBox2.Text = "";
            comboBox3.SelectedIndex = -1;
            comboBox3.Text = "";

            numericUpDown5.Value = 0;
            numericUpDown2.Value = 0;
            textBox1.Text = "0,00";

            numericUpDown6.Value = 0;
            numericUpDown4.Value = 0;

            chkAtivo.Checked = true;
            dateTimePicker1.Value = DateTime.Now;

            textBox3.Focus();
        }

        // 4. BOTÃO NOVO (no Designer está ligado em button1_Click_1)
        private void button1_Click_1(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // 5. BOTÃO EXCLUIR (no Designer está ligado em button4_Click)
        private void button4_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Deseja realmente excluir/limpar os dados atuais?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta == DialogResult.Yes)
            {
                LimparCampos();
            }
        }

        // Eventos extras ligados ao Designer
        private void txtMargem_Click(object sender, EventArgs e) { }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void lbTitulo_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}