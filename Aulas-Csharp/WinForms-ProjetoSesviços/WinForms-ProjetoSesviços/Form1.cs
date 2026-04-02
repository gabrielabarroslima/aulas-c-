using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Reflection;
using System.Runtime.Versioning;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinForms_ProjetoSesviços
{
    public partial class Form1 : Form
    {
        //instância adicionada:
        private readonly List<ItemServico> _itens = new List<ItemServico>();

        private const decimal LIMITE_ALERTA = 1000m;

        private readonly CultureInfo _ptbr = new CultureInfo("pt-BR");

        //variáveis para impressão
        private List<string> _linhasParaImprir = new();
        private int _linhaAtual = 0;

        public Form1()
        {
            InitializeComponent();


            //tooltip -> dicas nos campos
            #region INSTRUCAO_CAMPO
            toolTip1.SetToolTip(txtServico, "Escreva o serviço (ex.: Instalação Elétrica)");
            toolTip1.SetToolTip(nmQtd, "Insira um valor inteiro.");
            toolTip1.SetToolTip(txtValUnitario, "Insira o valor do serviço.");
            toolTip1.SetToolTip(btnAdicionar, "Clique para adicionar os dados na lista.");
            toolTip1.SetToolTip(btnLimpar, "Clique para limpar os campos. ");
            toolTip1.SetToolTip(btnRemover, "Selecione um item da lista e clique para remover! ");
            #endregion
            //icones da notificação

            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Visible = true;
        }

        //função de formatação do listbox

        #region CALCULAR_ORCAMENTO

        //funcao calcular total

        private decimal CalcularTotal() => _itens.Sum(x => x.SubTotal);

        private void AtualizarTotal()
        {
            var total = CalcularTotal();
            lblTotal.Text = total.ToString("C");

            //sinalização visual simples
            lblTotal.ForeColor = total > LIMITE_ALERTA ? Color.DarkRed : Color.DarkGreen;
            lblTotal.Font = new Font(lblTotal.Font, FontStyle.Bold);

        }
        #endregion

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
        }

        #region ADICIONAR_SERVICO   
        public string FormatarItem(ItemServico item)
        {
            return $"{item.Data:dd/MM/yyyy} | {item.Descrição} | Qtd: {item.Quantidade} | Vlr: {item.ValorUnitário.ToString("C", _ptbr)} | SubTotal: {item.SubTotal.ToString("C", _ptbr)}";
        }
        private void btnAdicionar_Click(object sender, EventArgs e)
        {

            try
            {
                //validar o campo do txtServicos se está preenchido!
                if (txtServico.Text == string.Empty)
                {
                    MessageBox.Show("Informe o Serviço.", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtServico.Focus();
                    return;
                }
                else
                {
                    //VAR É UMA VARIÁVEL GENÉRICA (um tipo indeterminado)
                    var data = dtData.Value.Date;
                    var qtd = nmQtd.Value;
                    var valor = decimal.Parse(txtValUnitario.Text);
                    var subtotal = qtd * valor;

                    //atribuir as vars para os elementos da lista
                    //titulo da lista
                    var item = new ItemServico //add uma instância 
                    {
                        Descrição = txtServico.Text,
                        Data = data,
                        Quantidade = qtd,
                        ValorUnitário = valor,
                        SubTotal = subtotal

                    };
                    _itens.Add(item);
                    //a linha abaixo está adicionando itens na lista da tela
                    lstItens.Items.Add(FormatarItem(item));
                    LimparCampos();
                    AtualizarTotal();

                    //notificações
                    if (data == DateTime.Today)
                    {
                        notifyIcon1.BalloonTipTitle = "Lembrete";
                        notifyIcon1.BalloonTipText = "Serviço marcado para HOJE";
                        notifyIcon1.ShowBalloonTip(3000);
                    }
                    if (CalcularTotal() > LIMITE_ALERTA)
                    {
                        notifyIcon1.BalloonTipTitle = "Atenção no Orçamento";
                        notifyIcon1.BalloonTipText = $"Total Geral acima de {LIMITE_ALERTA.ToString("C", _ptbr)}";
                        notifyIcon1.ShowBalloonTip(3000);
                    }
                }
            }
            catch (Exception)
            {

                //vamos capturar os valores dos elementos de tela, mas antes declarar as variáveis globais
            }
        }
        #endregion

        #region LIMPAR_CAMPOS
        public void LimparCampos()
        {
            txtServico.Clear();
            txtValUnitario.Clear();
            nmQtd.Value = 1;
            dtData.Value = DateTime.Today;
            txtServico.Focus();
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        #endregion
        #region REMOVER_ITEM
        private void btnRemover_Click(object sender, EventArgs e)
        {
            //ao clicar em uma linha do serviço poderá excluir o serviço

            var index = lstItens.SelectedIndex;
            if (index < 0 || index >= _itens.Count)
            {
                MessageBox.Show("Selecione um item na lista para remover", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DialogResult.Yes == MessageBox.Show("Tem certeza que deseja apagar o registro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                //Sua rotina de exclusão
                _itens.RemoveAt(index);
                lstItens.Items.RemoveAt(index);

                //Confirmando exclusão para o usuário
                MessageBox.Show("Registro apagado com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarTotal();
            }
            #endregion
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if(_itens.Count == 0){

                MessageBox.Show("Não há itens para imprimir!", "Informação!", MessageBoxButtons.OK, MessageBoxIcon.Information );
                    return;


                    }
                //vai mostrar o relatorio como texto simples (linhas)
                _linhasParaImprir = MontarRelatorioTexto(); //funcao
                _linhaAtual = 0;

                using var pd = new PrintDocument();
                pd.DocumentName = "Orçamento de Serviços";
                pd.PrintPage += Pd_PrintPage; //funcao

                //usuario vai escolher a impressora -> selecione
                //Microsoft Print To PDF

                using var dlg = new  PrintDialog { Document=pd, UseEXDialog = true };
                if (dlg.ShowDialog(this) == DialogResult.OK) {
                    try { pd.Print(); } catch  (Exception ex)
                    {
                        MessageBox.Show("Falha ao imprimir!" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                }
            catch (Exception)
            {


            }

        }
        //desenhar as linhas na página com paginação simples
        private void Pd_PrintPage(object? sender, PrintPageEventArgs e)
        {
            var fonte = new Font("Consolas", 10);
            float linhaH=fonte.GetHeight(e.Graphics) + 4;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            //definir um cabeçalho
            e.Graphics.DrawString("Orçamento de Serviços",
            new Font("Segoe UI", 14, FontStyle.Bold),
            Brushes.Black, x, y);
            y += linhaH * 2;

            //vai escrever linhas até acabar a página
            while (_linhaAtual < _linhasParaImprir.Count)
            {
                if (y + linhaH > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
                e.Graphics.DrawString(_linhasParaImprir[_linhaAtual], fonte, Brushes.Black, x, y);
                y += linhaH;
                _linhaAtual++;
            }
            e.HasMorePages = false; // terminou
        }
        //gera o texto do relatório - simples
        private List<string> MontarRelatorioTexto()
        {
            var linhas = new List<string>();
            var sb = new StringBuilder();
            linhas.Add($"Data do relatório: {DateTime.Now: dd/mm/yyyy HH:mm}");
            linhas.Add($"Data Limite do Orçamento: {DateTime.Now.AddDays(7)}");
            linhas.Add(new string('-', 80));//aspas simples
            linhas.Add("DATA               DESCRIÇÃO           QTD          VL.UN         SUBTOTAL");
            linhas.Add(new string('-', 80));//aspas simples

            decimal total = 0m;
            foreach (var it in _itens)
            {
                total += it.SubTotal;
                //vai fazer cortes para caber na largura
                string desc = (it.Descrição ?? "").Trim();
                if (desc.Length > 40) desc = desc.Substring(0, 39) + "...";

                //monta uma linha de "texto" sem alinhar perfeitamente 
                string linha = $"{it.Data:dd/mm/yyyy}         {desc.PadRight(14)}    {it.Quantidade,4}         {it.ValorUnitário.ToString("C", _ptbr)}      {it.SubTotal.ToString("C", _ptbr)}";
                linhas.Add(linha);
            }
            linhas.Add(new string('-', 80));//aspas simples
            linhas.Add($"TOTAL: {total.ToString("C", _ptbr)}");
            return linhas;
        }
        }
}


