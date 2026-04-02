namespace PROJETOSFORMSMEDIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        decimal media, Nota1, Nota2, Nota3, Nota4;
        private void txtNota1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtNota2_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtNota3_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtNota4_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Nota1 = decimal.Parse(txtNota1.Text);
            Nota2 = decimal.Parse(txtNota2.Text);
            Nota3 = decimal.Parse(txtNota3.Text);
            Nota4 = decimal.Parse(txtNota4.Text);
            media = (Nota1 + Nota2 + Nota3 + Nota4) / 4;
            lblResultado.Text = media.ToString();
            if (media >= 8)
            {
                lblSituacao.Text = "Aprovado";
            }
            else if (media >= 4 && media < 8)
            {
                lblSituacao.Text = "Recuperação";
            }
            else
            {
                lblSituacao.Text = "Reprovado";
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            txtNota4.Clear();
            lblSituacao.Text = "";
            lblResultado.Text = "";
            txtNota1.Focus();
          

        }
    }
}
