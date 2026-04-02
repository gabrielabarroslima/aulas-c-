namespace Form1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //habilitar o lblData para exibir a data de hj
            lblData.Text = DateTime.Now.ToLongDateString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //habilitar a lblHora para exibir as horas
            lblHora.Text = DateTime.Now.ToLongTimeString();
            lblTimer.Text = DateTime.Now.ToLongTimeString();
        }

        private void lblTimer_Click(object sender, EventArgs e)
        {

        }

        private void cbNomes_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ao alterar o nome selecionado vai exibir na lblCombo
            lblCombo.Text = cbNomes.Text;
        }

        private void rbMasculino_CheckedChanged(object sender, EventArgs e)
        {
            //ao alterar o checked vai atribuir o texto para a lblradiobutton
            lblRadioButton.Text = "M";

        }

        private void rbFeminino_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioButton.Text = "F";
        }

        private void ckBranco_CheckedChanged(object sender, EventArgs e)
        {
            // ao clicar no ckBranco deverá desmarcar o ckPreto
            if (ckBranco.Checked == true)
            {
                ckPreto.Checked = false;
                lblCheckBox.Text = "Branco";
            }
            else
            {
                lblCheckBox.Text = "";
            }
        }

        private void ckPreto_CheckedChanged(object sender, EventArgs e)
        {
            // ao clicar no ckPreto deverá desmarcar o ckBranco
            if (ckPreto.Checked == true)
            {
                ckBranco.Checked = false;
                lblCheckBox.Text = "Preto";
            }
            else
            {
                lblCheckBox.Text = "";
            }
        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void dtCalendario_ValueChanged(object sender, EventArgs e)
        {
            lblDateTime.Text = dtCalendario.Value.ToShortDateString();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            //ao clicar no botão enviar vai capturar o texto do txtMensagem e mostrar no MessageBox
            MessageBox.Show(txtMensagem.Text, "MessageBox", MessageBoxButtons.OK, MessageBoxIcon.Hand);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnExibir_Click(object sender, EventArgs e)
        {
            lblMascara.Text = lblMascara.Text;
            MessageBox.Show("CPF OK!", "Sistema TI24", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblData_Click(object sender, EventArgs e)
        {

        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }
    }
}

