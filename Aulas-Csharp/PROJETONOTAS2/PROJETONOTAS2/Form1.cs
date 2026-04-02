namespace PROJETONOTAS2
{
    public partial class Form1 : Form
    {

        decimal media, Nota1, Nota2, Nota3, Nota4;
        public Form1()
        {
            InitializeComponent();
            lblData.Text = DateTime.Now.ToShortDateString();
            lblDia.Text = DateTime.Now.ToLongDateString();
            lblHora.Text = DateTime.Now.ToLongTimeString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
            lblDia.Text = DateTime.Now.ToLongTimeString();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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
                lblSituacao.ForeColor = Color.Green;
            }
            else if (media >= 4 && media < 8)
            {
                lblSituacao.Text = "Recuperação";
                lblSituacao.ForeColor = Color.Orange;
            }
            else
            {
                lblSituacao.Text = "Reprovado";
                lblSituacao.ForeColor = Color.Red;
            }
        }

        private void button2_Click(object sender, EventArgs e)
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
