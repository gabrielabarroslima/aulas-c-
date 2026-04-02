namespace Atividade_UC12
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label2 = new Label();
            groupBox1 = new GroupBox();
            dtData = new DateTimePicker();
            label5 = new Label();
            cbProduto = new ComboBox();
            label4 = new Label();
            cbMarca = new ComboBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            txtSubTotal = new TextBox();
            label11 = new Label();
            npQuantidade = new NumericUpDown();
            txtProdutoEscolhido = new TextBox();
            txtValUnitario = new TextBox();
            btnAdicionar = new Button();
            numericUpDown1 = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            gbPgt = new GroupBox();
            rbDebito = new RadioButton();
            lblObservacao = new Label();
            label9 = new Label();
            rbCredito = new RadioButton();
            rbDinheiro = new RadioButton();
            rbPix = new RadioButton();
            groupBox4 = new GroupBox();
            btnImprimirRecibo = new Button();
            btnLimpar = new Button();
            btnEfetuarVenda = new Button();
            txtTotalFinal = new TextBox();
            label13 = new Label();
            txtTotalBruto = new TextBox();
            label12 = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblData = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            lblItensVendas = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            lblTotalAcumulado = new ToolStripStatusLabel();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)npQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            gbPgt.SuspendLayout();
            groupBox4.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Design_sem_nome_removebg_preview;
            pictureBox1.Location = new Point(591, -14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(318, 387);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 25F, FontStyle.Bold);
            label2.Location = new Point(145, 37);
            label2.Name = "label2";
            label2.Size = new Size(284, 48);
            label2.TabIndex = 2;
            label2.Text = "Ovos de Páscoa!";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtData);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cbProduto);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cbMarca);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(16, 116);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(569, 210);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Escolha do Produto";
            // 
            // dtData
            // 
            dtData.Format = DateTimePickerFormat.Short;
            dtData.Location = new Point(126, 140);
            dtData.Name = "dtData";
            dtData.Size = new Size(411, 32);
            dtData.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(20, 144);
            label5.Name = "label5";
            label5.Size = new Size(55, 25);
            label5.TabIndex = 4;
            label5.Text = "Data:";
            // 
            // cbProduto
            // 
            cbProduto.FormattingEnabled = true;
            cbProduto.Location = new Point(126, 85);
            cbProduto.Name = "cbProduto";
            cbProduto.Size = new Size(411, 33);
            cbProduto.TabIndex = 3;
            cbProduto.SelectedIndexChanged += cbProduto_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(20, 93);
            label4.Name = "label4";
            label4.Size = new Size(53, 25);
            label4.TabIndex = 2;
            label4.Text = "Item:";
            // 
            // cbMarca
            // 
            cbMarca.FormattingEnabled = true;
            cbMarca.Location = new Point(126, 39);
            cbMarca.Name = "cbMarca";
            cbMarca.Size = new Size(411, 33);
            cbMarca.TabIndex = 1;
            cbMarca.SelectedIndexChanged += cbMarca_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 42);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 0;
            label3.Text = "Marca:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtSubTotal);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(npQuantidade);
            groupBox2.Controls.Add(txtProdutoEscolhido);
            groupBox2.Controls.Add(txtValUnitario);
            groupBox2.Controls.Add(btnAdicionar);
            groupBox2.Controls.Add(numericUpDown1);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(12, 344);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(885, 168);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Visão Geral";
            // 
            // txtSubTotal
            // 
            txtSubTotal.Location = new Point(646, 130);
            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.Size = new Size(233, 32);
            txtSubTotal.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(552, 137);
            label11.Name = "label11";
            label11.Size = new Size(88, 25);
            label11.TabIndex = 16;
            label11.Text = "SubTotal:";
            // 
            // npQuantidade
            // 
            npQuantidade.Location = new Point(179, 115);
            npQuantidade.Name = "npQuantidade";
            npQuantidade.Size = new Size(120, 32);
            npQuantidade.TabIndex = 15;
            // 
            // txtProdutoEscolhido
            // 
            txtProdutoEscolhido.Location = new Point(179, 31);
            txtProdutoEscolhido.Name = "txtProdutoEscolhido";
            txtProdutoEscolhido.Size = new Size(341, 32);
            txtProdutoEscolhido.TabIndex = 14;
            // 
            // txtValUnitario
            // 
            txtValUnitario.Location = new Point(179, 73);
            txtValUnitario.Name = "txtValUnitario";
            txtValUnitario.Size = new Size(341, 32);
            txtValUnitario.TabIndex = 13;
            // 
            // btnAdicionar
            // 
            btnAdicionar.ForeColor = Color.Black;
            btnAdicionar.Location = new Point(552, 50);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(155, 55);
            btnAdicionar.TabIndex = 12;
            btnAdicionar.Text = "Adicionar Itens";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(204, 188);
            numericUpDown1.Margin = new Padding(5);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(189, 32);
            numericUpDown1.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(10, 115);
            label8.Name = "label8";
            label8.Size = new Size(115, 25);
            label8.TabIndex = 10;
            label8.Text = "Quantidade:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(10, 73);
            label7.Name = "label7";
            label7.Size = new Size(119, 25);
            label7.TabIndex = 8;
            label7.Text = "Val. Unitário:";
            // 
            // label6
            // 
            label6.ForeColor = Color.White;
            label6.Location = new Point(10, 34);
            label6.Name = "label6";
            label6.Size = new Size(195, 25);
            label6.TabIndex = 6;
            label6.Text = "Produto Escolhido:";
            // 
            // gbPgt
            // 
            gbPgt.Controls.Add(rbDebito);
            gbPgt.Controls.Add(lblObservacao);
            gbPgt.Controls.Add(label9);
            gbPgt.Controls.Add(rbCredito);
            gbPgt.Controls.Add(rbDinheiro);
            gbPgt.Controls.Add(rbPix);
            gbPgt.ForeColor = Color.White;
            gbPgt.Location = new Point(16, 533);
            gbPgt.Name = "gbPgt";
            gbPgt.Size = new Size(881, 135);
            gbPgt.TabIndex = 5;
            gbPgt.TabStop = false;
            gbPgt.Text = "Pagamento";
            // 
            // rbDebito
            // 
            rbDebito.AutoSize = true;
            rbDebito.ForeColor = Color.White;
            rbDebito.Location = new Point(776, 43);
            rbDebito.Name = "rbDebito";
            rbDebito.Size = new Size(86, 29);
            rbDebito.TabIndex = 5;
            rbDebito.TabStop = true;
            rbDebito.Text = "Débito";
            rbDebito.UseVisualStyleBackColor = true;
            rbDebito.CheckedChanged += rbDebito_CheckedChanged;
            // 
            // lblObservacao
            // 
            lblObservacao.AutoSize = true;
            lblObservacao.ForeColor = Color.White;
            lblObservacao.Location = new Point(408, 99);
            lblObservacao.Name = "lblObservacao";
            lblObservacao.Size = new Size(73, 25);
            lblObservacao.TabIndex = 4;
            lblObservacao.Text = "label10";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(288, 99);
            label9.Name = "label9";
            label9.Size = new Size(123, 25);
            label9.TabIndex = 3;
            label9.Text = "Observações:";
            // 
            // rbCredito
            // 
            rbCredito.AutoSize = true;
            rbCredito.ForeColor = Color.White;
            rbCredito.Location = new Point(487, 43);
            rbCredito.Name = "rbCredito";
            rbCredito.Size = new Size(92, 29);
            rbCredito.TabIndex = 2;
            rbCredito.TabStop = true;
            rbCredito.Text = "Crédito";
            rbCredito.UseVisualStyleBackColor = true;
            rbCredito.CheckedChanged += rbCredito_CheckedChanged;
            // 
            // rbDinheiro
            // 
            rbDinheiro.AutoSize = true;
            rbDinheiro.ForeColor = Color.White;
            rbDinheiro.Location = new Point(213, 43);
            rbDinheiro.Name = "rbDinheiro";
            rbDinheiro.Size = new Size(103, 29);
            rbDinheiro.TabIndex = 1;
            rbDinheiro.TabStop = true;
            rbDinheiro.Text = "Dinheiro";
            rbDinheiro.UseVisualStyleBackColor = true;
            rbDinheiro.CheckedChanged += rbDinheiro_CheckedChanged;
            // 
            // rbPix
            // 
            rbPix.AutoSize = true;
            rbPix.ForeColor = Color.White;
            rbPix.Location = new Point(6, 43);
            rbPix.Name = "rbPix";
            rbPix.Size = new Size(57, 29);
            rbPix.TabIndex = 0;
            rbPix.TabStop = true;
            rbPix.Text = "PIX";
            rbPix.UseVisualStyleBackColor = true;
            rbPix.CheckedChanged += rbPix_CheckedChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnImprimirRecibo);
            groupBox4.Controls.Add(btnLimpar);
            groupBox4.Controls.Add(btnEfetuarVenda);
            groupBox4.Controls.Add(txtTotalFinal);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(txtTotalBruto);
            groupBox4.Controls.Add(label12);
            groupBox4.Location = new Point(22, 684);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(869, 206);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumo Final";
            // 
            // btnImprimirRecibo
            // 
            btnImprimirRecibo.Location = new Point(661, 140);
            btnImprimirRecibo.Name = "btnImprimirRecibo";
            btnImprimirRecibo.Size = new Size(173, 48);
            btnImprimirRecibo.TabIndex = 6;
            btnImprimirRecibo.Text = "Imprimir Recibo";
            btnImprimirRecibo.UseVisualStyleBackColor = true;
            btnImprimirRecibo.Click += btnImprimirRecibo_Click_1;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(358, 140);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(173, 48);
            btnLimpar.TabIndex = 5;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click_1;
            // 
            // btnEfetuarVenda
            // 
            btnEfetuarVenda.Location = new Point(14, 140);
            btnEfetuarVenda.Name = "btnEfetuarVenda";
            btnEfetuarVenda.Size = new Size(173, 48);
            btnEfetuarVenda.TabIndex = 4;
            btnEfetuarVenda.Text = "Efetuar Venda";
            btnEfetuarVenda.UseVisualStyleBackColor = true;
            btnEfetuarVenda.Click += btnEfetuarVenda_Click;
            // 
            // txtTotalFinal
            // 
            txtTotalFinal.Location = new Point(119, 89);
            txtTotalFinal.Name = "txtTotalFinal";
            txtTotalFinal.Size = new Size(375, 32);
            txtTotalFinal.TabIndex = 3;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.ForeColor = Color.White;
            label13.Location = new Point(12, 92);
            label13.Name = "label13";
            label13.Size = new Size(101, 25);
            label13.TabIndex = 2;
            label13.Text = "Total Final:";
            // 
            // txtTotalBruto
            // 
            txtTotalBruto.Location = new Point(120, 45);
            txtTotalBruto.Name = "txtTotalBruto";
            txtTotalBruto.Size = new Size(374, 32);
            txtTotalBruto.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = Color.White;
            label12.Location = new Point(12, 45);
            label12.Name = "label12";
            label12.Size = new Size(107, 25);
            label12.TabIndex = 0;
            label12.Text = "Total Bruto:";
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Microsoft Sans Serif", 11.25F);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lblData, toolStripStatusLabel3, lblItensVendas, toolStripStatusLabel5, lblTotalAcumulado });
            statusStrip1.Location = new Point(0, 899);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(909, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Microsoft Sans Serif", 9F);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(36, 17);
            toolStripStatusLabel1.Text = "Data:";
            // 
            // lblData
            // 
            lblData.Font = new Font("Microsoft Sans Serif", 9F);
            lblData.Name = "lblData";
            lblData.Size = new Size(124, 17);
            lblData.Text = "toolStripStatusLabel2";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Font = new Font("Microsoft Sans Serif", 9F);
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(100, 17);
            toolStripStatusLabel3.Text = "|| Itens na Venda:";
            // 
            // lblItensVendas
            // 
            lblItensVendas.Font = new Font("Microsoft Sans Serif", 9F);
            lblItensVendas.Name = "lblItensVendas";
            lblItensVendas.Size = new Size(124, 17);
            lblItensVendas.Text = "toolStripStatusLabel4";
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Font = new Font("Microsoft Sans Serif", 9F);
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(172, 17);
            toolStripStatusLabel5.Text = "|| Total Acumulado na Sessão:";
            // 
            // lblTotalAcumulado
            // 
            lblTotalAcumulado.Font = new Font("Microsoft Sans Serif", 9F);
            lblTotalAcumulado.Name = "lblTotalAcumulado";
            lblTotalAcumulado.Size = new Size(124, 17);
            lblTotalAcumulado.Text = "toolStripStatusLabel6";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.f7d8afa4049fd5a74aaf13420e6b7978_removebg_preview;
            pictureBox2.Location = new Point(435, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(118, 119);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SaddleBrown;
            ClientSize = new Size(909, 921);
            Controls.Add(pictureBox2);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox4);
            Controls.Add(gbPgt);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 14F);
            ForeColor = Color.White;
            Margin = new Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)npQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            gbPgt.ResumeLayout(false);
            gbPgt.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label2;
        private GroupBox groupBox1;
        private DateTimePicker dtData;
        private Label label5;
        private ComboBox cbProduto;
        private Label label4;
        private ComboBox cbMarca;
        private Label label3;
        private GroupBox groupBox2;
        private Button btnAdicionar;
        private NumericUpDown numericUpDown1;
        private Label label8;
        private Label label7;
        private GroupBox gbPgt;
        private Label label9;
        private RadioButton rbCredito;
        private RadioButton rbDinheiro;
        private RadioButton rbPix;
        private TextBox txtSubTotal;
        private Label label11;
        private NumericUpDown npQuantidade;
        private TextBox txtProdutoEscolhido;
        private TextBox txtValUnitario;
        private Label label6;
        private Label lblObservacao;
        private GroupBox groupBox4;
        private Button btnImprimirRecibo;
        private Button btnLimpar;
        private Button btnEfetuarVenda;
        private TextBox txtTotalFinal;
        private Label label13;
        private TextBox txtTotalBruto;
        private Label label12;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblData;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel lblItensVendas;
        private ToolStripStatusLabel toolStripStatusLabel5;
        private ToolStripStatusLabel lblTotalAcumulado;
        private RadioButton rbDebito;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PictureBox pictureBox2;
    }
}
