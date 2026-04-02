namespace Projetocalculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        decimal Valor1, Valor2, resultado;
        private void btnAdicao_Click(object sender, EventArgs e)
        {
            //validar se os campos estão preenchidos!
            if (txtValor1.Text == string.Empty || txtValor2.Text == "")
            {
                MessageBox.Show("Preencha os campos!", "Calculadora 1.0", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Valor1 = decimal.Parse(txtValor1.Text);
                Valor2 = decimal.Parse(txtValor2.Text);
                resultado = Valor1 + Valor2;
                lblResultado.Text = resultado.ToString();
            }
            }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (txtValor1.Text == string.Empty || txtValor2.Text == "")
            {
                MessageBox.Show("Preencha os campos!", "Calculadora 1.0", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Valor1 = decimal.Parse(txtValor1.Text);
                Valor2 = decimal.Parse(txtValor2.Text);
                resultado = Valor1 - Valor2;
                lblResultado.Text = resultado.ToString();
            }
        }

        private void btnMult_Click(object sender, EventArgs e)
        {
            if (txtValor1.Text == string.Empty || txtValor2.Text == "")
            {
                MessageBox.Show("Preencha os campos!", "Calculadora 1.0", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Valor1 = decimal.Parse(txtValor1.Text);
                Valor2 = decimal.Parse(txtValor2.Text);
                resultado = Valor1 * Valor2;
                lblResultado.Text = resultado.ToString();
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (txtValor1.Text == string.Empty || txtValor2.Text == "")
            {
                MessageBox.Show("Preencha os campos!", "Calculadora 1.0", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Valor1 = decimal.Parse(txtValor1.Text);
                Valor2 = decimal.Parse(txtValor2.Text);
                if (Valor2 == 0)
                {
                    MessageBox.Show("Valor 2 não pode ser 0(zero)!\nAltere para realizar a divisão!", "Calculadora 1.0", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else { 
                    resultado = Valor1 / Valor2;
               
                lblResultado.Text =Math.Round(resultado,2).ToString();
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtValor1.Clear();
            txtValor2.Clear();
            lblResultado.Text = "";
            txtValor1.Focus();
        }
    }
}
