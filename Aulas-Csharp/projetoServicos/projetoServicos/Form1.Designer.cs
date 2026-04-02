namespace projetoServicos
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
            lstitens = new ListBox();
            txtValor = new TextBox();
            label5 = new Label();
            nmQtd = new NumericUpDown();
            label4 = new Label();
            dtData = new DateTimePicker();
            label3 = new Label();
            txtServico = new TextBox();
            label2 = new Label();
            toolTip1 = new ToolTip(components);
            label6 = new Label();
            lblTotal = new Label();
            btnAdicionar = new Button();
            btnLimpar = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nmQtd).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(205, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(253, 25);
            label1.TabIndex = 0;
            label1.Text = "ORÇAMENTO DE SERVIÇOS";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(btnAdicionar);
            groupBox1.Controls.Add(lstitens);
            groupBox1.Controls.Add(txtValor);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(nmQtd);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtData);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtServico);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(41, 79);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(539, 316);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "PREENCHA OS CAMPOS";
           // groupBox1.Enter += this.groupBox1_Enter;
            // 
            // lstitens
            // 
            lstitens.FormattingEnabled = true;
            lstitens.ItemHeight = 21;
            lstitens.Location = new Point(11, 202);
            lstitens.Name = "lstitens";
            lstitens.Size = new Size(501, 88);
            lstitens.TabIndex = 8;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(334, 114);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(137, 29);
            txtValor.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(225, 118);
            label5.Name = "label5";
            label5.Size = new Size(103, 21);
            label5.TabIndex = 6;
            label5.Text = "VALOR UNIT.:";
            // 
            // nmQtd
            // 
            nmQtd.Location = new Point(58, 112);
            nmQtd.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nmQtd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nmQtd.Name = "nmQtd";
            nmQtd.Size = new Size(120, 29);
            nmQtd.TabIndex = 5;
            nmQtd.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 114);
            label4.Name = "label4";
            label4.Size = new Size(43, 21);
            label4.TabIndex = 4;
            label4.Text = "QTD:";
            // 
            // dtData
            // 
            dtData.Format = DateTimePickerFormat.Short;
            dtData.Location = new Point(67, 67);
            dtData.Name = "dtData";
            dtData.Size = new Size(111, 29);
            dtData.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 72);
            label3.Name = "label3";
            label3.Size = new Size(50, 21);
            label3.TabIndex = 2;
            label3.Text = "DATA:";
            // 
            // txtServico
            // 
            txtServico.Location = new Point(88, 32);
            txtServico.Name = "txtServico";
            txtServico.Size = new Size(383, 29);
            txtServico.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 36);
            label2.Name = "label2";
            label2.Size = new Size(76, 21);
            label2.TabIndex = 0;
            label2.Text = "SERVIÇO:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(63, 408);
            label6.Name = "label6";
            label6.Size = new Size(60, 21);
            label6.TabIndex = 2;
            label6.Text = "TOTAL:";
            label6.Click += this.label6_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(120, 408);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 21);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "lblTotal";
            lblTotal.Click += this.lblTotal_Click;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(14, 168);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(240, 28);
            btnAdicionar.TabIndex = 9;
            btnAdicionar.Text = "ADICIONAR";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(271, 168);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(241, 28);
            btnLimpar.TabIndex = 10;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(617, 447);
            Controls.Add(lblTotal);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nmQtd).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtValor;
        private Label label5;
        private NumericUpDown nmQtd;
        private Label label4;
        private DateTimePicker dtData;
        private Label label3;
        private TextBox txtServico;
        private Label label2;
        private ListBox lstitens;
        private ToolTip toolTip1;
        private Label label6;
        private Label lblTotal;
        private Button btnLimpar;
        private Button btnAdicionar;
    }
}
