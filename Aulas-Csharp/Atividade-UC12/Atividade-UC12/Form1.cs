using System.Drawing.Printing;

namespace Atividade_UC12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cbMarca.Items.Add("Garoto");
            cbMarca.Items.Add("Lacta");
            cbMarca.Items.Add("Kopenhagen");
            cbMarca.Items.Add("Nestlé");
            gbPgt.Enabled = false;
            btnImprimirRecibo.Enabled = false;
            lblData.Text = DateTime.Now.ToLongTimeString();
            npQuantidade.Value = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (cbMarca.Text == "Garoto")
            {
                pictureBox1.Image = Properties.Resources.GarotoLogo;
                cbProduto.Items.Clear();
                cbProduto.Items.Add("Ovo de Páscoa - Crocante");
                cbProduto.Items.Add("Ovo de Páscoa - Negresco");
                cbProduto.Items.Add("Ovo de Páscoa - Caribe");
            }
            if (cbMarca.Text == "Lacta")
            {
                pictureBox1.Image = Properties.Resources.LactaLogo;
                cbProduto.Items.Clear();
                cbProduto.Items.Add("Ovo de Páscoa - Ouro Branco");
                cbProduto.Items.Add("Ovo de Páscoa - Oreo");
                cbProduto.Items.Add("Ovo de Páscoa - Sonho de Valsa");
            }

            if (cbMarca.Text == "Kopenhagen")
            {
                pictureBox1.Image = Properties.Resources.KopenhagenLogo;
                cbProduto.Items.Clear();
                cbProduto.Items.Add("Ovo de Páscoa - Crocante");
                cbProduto.Items.Add("Ovo de Páscoa - Caramelo Salgado");
                cbProduto.Items.Add("Ovo de Páscoa - Black & White");
            }
            if (cbMarca.Text == "Nestlé")
            {
                pictureBox1.Image = Properties.Resources.nestleLogo;
                cbProduto.Items.Clear();
                cbProduto.Items.Add("Ovo de Páscoa - KitKat");
                cbProduto.Items.Add("Ovo de Páscoa - Alpino");
                cbProduto.Items.Add("Ovo de Páscoa - Prestigio");
            }
            LimparParcial();

        }

        private void cbProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProduto.Text == "Ovo de Páscoa - Crocante")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Crocante";
                txtValUnitario.Text = "65,00";
                pictureBox1.Image = Properties.Resources.OvoGarotoCrocante;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Negresco")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Negresco";
                txtValUnitario.Text = "60,00";
                pictureBox1.Image = Properties.Resources.OvoGarotoNegresco;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Caribe")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Caribe";
                txtValUnitario.Text = "50,00";
                pictureBox1.Image = Properties.Resources.OvoGarotoCaribe;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Ouro Branco")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Ouro Branco";
                txtValUnitario.Text = "80,00";
                pictureBox1.Image = Properties.Resources.OvoLactaOuroBranco;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Oreo")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Oreo";
                txtValUnitario.Text = "83,00";
                pictureBox1.Image = Properties.Resources.OvoLactaOreo;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Sonho de Valsa")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Sonho de Valsa";
                txtValUnitario.Text = "85,00";
                pictureBox1.Image = Properties.Resources.OvoLactaSonhoDeValsa;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Crocante")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Crocante";
                txtValUnitario.Text = "135,00";
                pictureBox1.Image = Properties.Resources.OvoKopenhagenCrocante;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Caramelo Salgado")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Caramelo Salgado";
                txtValUnitario.Text = "125,00";
                pictureBox1.Image = Properties.Resources.OvoKopenhagenCarameloSalgado;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Black & White")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Black & White";
                txtValUnitario.Text = "140,00";
                pictureBox1.Image = Properties.Resources.OvoKopenhagenBlackWhite;

            }
            if (cbProduto.Text == "Ovo de Páscoa - KitKat")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - KitKat";
                txtValUnitario.Text = "100,00";
                pictureBox1.Image = Properties.Resources.OvoNestleKitKat;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Alpino")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Alpino";
                txtValUnitario.Text = "99,99";
                pictureBox1.Image = Properties.Resources.OvoNestleAlpino;

            }
            if (cbProduto.Text == "Ovo de Páscoa - Prestigio")
            {
                txtProdutoEscolhido.Text = "Ovo de Páscoa - Prestigio";
                txtValUnitario.Text = "89,99";
                pictureBox1.Image = Properties.Resources.OvoNestlePrestigio;

            }

        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal qtd = npQuantidade.Value;
                decimal valUnitario = decimal.Parse(txtValUnitario.Text);
                decimal subtotal = qtd * valUnitario;
                txtSubTotal.Text = subtotal.ToString();
                gbPgt.Enabled = true;
            }
            catch (Exception)
            {


            }

        }

        private void rbPix_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                decimal totalDesconto = decimal.Parse(txtSubTotal.Text) * 0.97m;
                lblObservacao.ForeColor = Color.Green;
                txtTotalBruto.Text = txtSubTotal.Text;
                txtTotalFinal.Text = totalDesconto.ToString();
                lblObservacao.Text = "Você obteve 3% de desconto!";
            }
            catch (Exception)
            {


            }

        }

        private void rbDinheiro_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                decimal totalDesconto = decimal.Parse(txtSubTotal.Text) * 0.95m;
                lblObservacao.ForeColor = Color.Green;
                txtTotalBruto.Text = txtSubTotal.Text;
                txtTotalFinal.Text = totalDesconto.ToString();
                lblObservacao.Text = "Você obteve 5% de desconto!";
            }
            catch (Exception)
            {


            }

        }

        private void rbCredito_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                decimal totalDesconto = decimal.Parse(txtSubTotal.Text) + (decimal.Parse(txtSubTotal.Text) * 0.05m);
                lblObservacao.ForeColor = Color.Red;
                txtTotalBruto.Text = txtSubTotal.Text;
                txtTotalFinal.Text = totalDesconto.ToString();
                lblObservacao.Text = "Você obteve 5% de acréscimo!";
            }
            catch (Exception)
            {

            }

        }

        private void rbDebito_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtTotalBruto.Text = txtSubTotal.Text;
                txtTotalFinal.Text = txtSubTotal.Text;
                lblObservacao.Text = "Você não obteve desconto!";
            }
            catch (Exception)
            {


            }

        }

        private void btnEfetuarVenda_Click(object sender, EventArgs e)
        {
            try
            {

                btnImprimirRecibo.Enabled = true;
                lblItensVendas.Text = npQuantidade.Value.ToString();
                MessageBox.Show("Venda Realizada!\nImprima seu recido.", "Venda Concluída!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                decimal ValorGasto = decimal.Parse(txtTotalFinal.Text);
                decimal ValorAcumulado = ValorGasto;
                ValorAcumulado += ValorGasto;    
                lblTotalAcumulado.Text = ValorAcumulado.ToString();
                LimparParcial();
                //arrumar
            }
            catch (Exception)
            {


            }

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {

        }

        private void btnImprimirRecibo_Click(object sender, EventArgs e)
        {


        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float margem = 40f;

            float y = margem;

            var fonteTitulo = new Font("Segoe UI", 14, FontStyle.Bold);

            var fonteSub = new Font("Segoe UI", 11, FontStyle.Bold);

            var fonte = new Font("Consolas", 10);

            float alt = fonte.GetHeight(e.Graphics) + 4;


            e.Graphics.DrawString("Recibo - Venda", fonteTitulo, Brushes.Black, margem, y);

            y += alt * 2;






            y += alt;

            // Emprestados

            e.Graphics.DrawString("Resumo da Compra", fonteSub, Brushes.Black, margem, y); y += alt;



            if (y > e.MarginBounds.Bottom) { e.HasMorePages = true; return; }

            e.Graphics.DrawString($"Produto Escolhido: {txtProdutoEscolhido.Text}\n{dtData.Value}\nValor Bruto:{txtTotalBruto.Text}\nValor Final:{txtTotalFinal.Text}\nQuantidade: {npQuantidade.Value}",

            fonte, Brushes.Black, margem, y);

            y += alt;




            e.HasMorePages = false;
        }


        private void btnImprimirRecibo_Click_1(object sender, EventArgs e)
        {
            try
            {
                var pd = new PrintDocument();
                pd.DocumentName = "Recibo";
                pd.PrintPage += printDocument1_PrintPage;
                using var dlg = new PrintDialog
                {
                    Document = pd,
                    UseEXDialog = true
                };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    pd.Print();
            }
            catch (Exception)
            {


            }
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            LimparTudo();
        }
        private void LimparParcial()
        {
            npQuantidade.Value = 1;
           gbPgt.Enabled = false;
           btnImprimirRecibo.Enabled = false;
            txtSubTotal.Clear();
            txtTotalBruto.Clear();
            rbCredito.Enabled = false;
            rbPix.Enabled = false;
            rbDebito.Enabled = false;
            rbDinheiro.Enabled = false;
            txtTotalFinal.Clear();
            pictureBox1.Image = Properties.Resources.f7d8afa4049fd5a74aaf13420e6b7978_removebg_preview;
        }
     
        private void LimparTudo()
        {
            cbMarca.SelectedIndex = -1;
            cbProduto.SelectedIndex = -1;
            txtProdutoEscolhido.Clear();
            txtSubTotal.Clear();
            txtTotalBruto.Clear();
            txtValUnitario.Clear();
            txtTotalFinal.Clear();
            npQuantidade.Value = 1;
            rbCredito.Enabled = false;
            rbPix.Enabled = false;
            rbDebito.Enabled = false;
            rbDinheiro.Enabled = false;
            lblObservacao.Text = "";
            gbPgt.Enabled = false;
            btnImprimirRecibo.Enabled = false;
            pictureBox1.Image = Properties.Resources.f7d8afa4049fd5a74aaf13420e6b7978_removebg_preview;
        }
    }
}
