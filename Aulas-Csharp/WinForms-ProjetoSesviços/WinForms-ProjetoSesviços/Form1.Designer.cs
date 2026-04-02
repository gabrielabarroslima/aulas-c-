namespace WinForms_ProjetoSesviços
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnRemover = new Button();
            label7 = new Label();
            lblHora = new Label();
            txtServico = new TextBox();
            nmQtd = new NumericUpDown();
            dtData = new DateTimePicker();
            txtValUnitario = new TextBox();
            btnLimpar = new Button();
            btnAdicionar = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lstItens = new ListBox();
            label6 = new Label();
            lblTotal = new Label();
            toolTip1 = new ToolTip(components);
            timer1 = new System.Windows.Forms.Timer(components);
            notifyIcon1 = new NotifyIcon(components);
            btnImprimir = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nmQtd).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(219, 29);
            label1.Name = "label1";
            label1.Size = new Size(223, 21);
            label1.TabIndex = 0;
            label1.Text = "ORÇAMENTOS DE SERVIÇOS";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRemover);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(lblHora);
            groupBox1.Controls.Add(txtServico);
            groupBox1.Controls.Add(nmQtd);
            groupBox1.Controls.Add(dtData);
            groupBox1.Controls.Add(txtValUnitario);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(btnAdicionar);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(23, 75);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(615, 196);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "PREENCHA OS CAMPOS";
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(404, 147);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(174, 33);
            btnRemover.TabIndex = 10;
            btnRemover.Text = "REMOVER";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(361, 70);
            label7.Name = "label7";
            label7.Size = new Size(82, 21);
            label7.TabIndex = 8;
            label7.Text = "HORÁRIO:";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblHora.Location = new Point(467, 70);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(53, 21);
            lblHora.TabIndex = 9;
            lblHora.Text = "label8";
            // 
            // txtServico
            // 
            txtServico.Location = new Point(91, 30);
            txtServico.Name = "txtServico";
            txtServico.Size = new Size(500, 29);
            txtServico.TabIndex = 1;
            // 
            // nmQtd
            // 
            nmQtd.Location = new Point(91, 98);
            nmQtd.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nmQtd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nmQtd.Name = "nmQtd";
            nmQtd.Size = new Size(133, 29);
            nmQtd.TabIndex = 3;
            nmQtd.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtData
            // 
            dtData.Format = DateTimePickerFormat.Short;
            dtData.Location = new Point(91, 64);
            dtData.Name = "dtData";
            dtData.Size = new Size(133, 29);
            dtData.TabIndex = 2;
            dtData.Value = new DateTime(2025, 10, 6, 0, 0, 0, 0);
            // 
            // txtValUnitario
            // 
            txtValUnitario.Location = new Point(467, 98);
            txtValUnitario.Name = "txtValUnitario";
            txtValUnitario.Size = new Size(124, 29);
            txtValUnitario.TabIndex = 4;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(213, 147);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(174, 33);
            btnLimpar.TabIndex = 6;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(26, 147);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(169, 33);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "ADICIONAR";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(361, 101);
            label5.Name = "label5";
            label5.Size = new Size(103, 21);
            label5.TabIndex = 3;
            label5.Text = "VALOR UNIT.:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 101);
            label4.Name = "label4";
            label4.Size = new Size(43, 21);
            label4.TabIndex = 2;
            label4.Text = "QTD:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 70);
            label3.Name = "label3";
            label3.Size = new Size(50, 21);
            label3.TabIndex = 1;
            label3.Text = "DATA:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 35);
            label2.Name = "label2";
            label2.Size = new Size(76, 21);
            label2.TabIndex = 0;
            label2.Text = "SERVIÇO:";
            // 
            // lstItens
            // 
            lstItens.FormattingEnabled = true;
            lstItens.IntegralHeight = false;
            lstItens.ItemHeight = 21;
            lstItens.Location = new Point(23, 277);
            lstItens.Name = "lstItens";
            lstItens.SelectionMode = SelectionMode.MultiSimple;
            lstItens.Size = new Size(615, 88);
            lstItens.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(275, 388);
            label6.Name = "label6";
            label6.Size = new Size(64, 21);
            label6.TabIndex = 3;
            label6.Text = "TOTAL :";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 16F);
            lblTotal.Location = new Point(337, 383);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(82, 30);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "lblTotal";
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 200;
            toolTip1.IsBalloon = true;
            toolTip1.ReshowDelay = 100;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.ToolTipTitle = "Sistema Orçamentos";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(522, 373);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(116, 51);
            btnImprimir.TabIndex = 8;
            btnImprimir.Text = "Imprimir Orçamento";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(650, 430);
            Controls.Add(btnImprimir);
            Controls.Add(lblTotal);
            Controls.Add(label6);
            Controls.Add(lstItens);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Orçamento";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nmQtd).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button btnLimpar;
        private Button btnAdicionar;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ListBox lstItens;
        private Label label6;
        private Label lblTotal;
        private DateTimePicker dtData;
        private TextBox txtValUnitario;
        private NumericUpDown nmQtd;
        private TextBox txtServico;
        private ToolTip toolTip1;
        private System.Windows.Forms.Timer timer1;
        private Label label7;
        private Label lblHora;
        private NotifyIcon notifyIcon1;
        private Button btnRemover;
        private Button btnImprimir;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}
