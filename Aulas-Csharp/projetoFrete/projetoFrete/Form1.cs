namespace projetoFrete
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int UF, tamanho = 0, ajudante = 0, total;
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cbUF_SelectedIndexChanged(object sender, EventArgs e)
        {



        }



        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cbUF.SelectedIndex == -1 || cbTamanho.SelectedIndex == -1 || cbAjudante.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha os campos!", "Calculadora de Frete", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {

                switch (cbUF.SelectedItem.ToString())
                {
                    case "SP":
                        UF = 1000;

                        lblUfTaxa.Text = "R$1000,00";
                        break;
                    case "RJ":
                        UF = 1200;

                        lblUfTaxa.Text = "R$1200,00";
                        break;
                    case "MG":
                        UF = 1500;

                        lblUfTaxa.Text = "R$1500,00";
                        break;
                    case "PR":
                        UF = 1800;

                        lblUfTaxa.Text = "R$1800,00";
                        break;

                    default:

                        UF = 500;

                        lblUfTaxa.Text = "R$500,00";

                        break;
                }

                switch (cbTamanho.SelectedItem.ToString())
                {
                    case "Pequeno":
                        tamanho = 500;

                        lblCaminhaoPreco.Text = "R$500,00";
                        break;
                    case "Médio":
                        tamanho = 800;

                        lblCaminhaoPreco.Text = "R$800,00";
                        break;
                    case "Grande":
                        tamanho = 1200;

                        lblCaminhaoPreco.Text = " R$1200,00";
                        break;
                }

                ajudante = int.Parse(cbAjudante.SelectedItem.ToString());
                lblAjudantes.Text = ajudante.ToString();
                total = UF + tamanho + (ajudante * 200);
                lblResultado.Text = total.ToString("C");

            }
        }



        private void lblUfTaxa_Click(object sender, EventArgs e)
        {

        }

        private void cbTamanho_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            cbAjudante.SelectedIndex = -1;
            cbUF.SelectedIndex = -1;
            cbTamanho.SelectedIndex = -1;
            lblAjudantes.Text = "";
            lblCaminhaoPreco.Text = "";
            lblResultado.Text = "";
            lblUfTaxa.Text = "";
           cbUF.Focus();

        }
    }



}


