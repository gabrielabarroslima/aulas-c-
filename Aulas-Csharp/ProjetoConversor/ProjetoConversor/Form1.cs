namespace ProjetoConversor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        decimal temperatura, resultado;
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            temperatura = decimal.Parse(txtTemp.Text);
            if (txtTemp.Text == "")
            {
                MessageBox.Show("O valor não pode estar vazio!", "Conversor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (rbCF.Checked)
            {
                resultado = (temperatura * 9 / 5) + 32;
                lblResultado.Text = resultado.ToString() + "ºF";
            }
            else
            {
                resultado = (temperatura - 32) * 5 / 9;
                lblResultado.Text = Math.Round(resultado).ToString() + "°C";
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            rbCF.Checked = false;
            rbFC.Checked = false;
            txtTemp.Clear();
            lblResultado.Text = "";
            txtTemp.Focus();

        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            rbCF.Checked = false;
            rbFC.Checked = false;
            txtTemp.Clear();
            lblResultado.Text = "";
            txtTemp.Focus();
        }
    }
}
