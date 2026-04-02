namespace projetoFrete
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
            cbUF = new ComboBox();
            cbTamanho = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label5 = new Label();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            groupBox3 = new GroupBox();
            label9 = new Label();
            cbAjudante = new ComboBox();
            label10 = new Label();
            pictureBox4 = new PictureBox();
            lblResultado = new Label();
            btnCalcular = new Button();
            lblAjudantes = new Label();
            lblCaminhaoPreco = new Label();
            lblUfTaxa = new Label();
            label7 = new Label();
            label8 = new Label();
            pictureBox5 = new PictureBox();
            label11 = new Label();
            groupBox4 = new GroupBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label15 = new Label();
            btnLimpar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // cbUF
            // 
            cbUF.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUF.Font = new Font("Segoe UI", 12F);
            cbUF.FormattingEnabled = true;
            cbUF.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RN", "RS", "RJ", "RO", "RR", "SC", "SP", "SE", "TO" });
            cbUF.Location = new Point(11, 60);
            cbUF.Name = "cbUF";
            cbUF.Size = new Size(114, 29);
            cbUF.TabIndex = 0;
            cbUF.SelectedIndexChanged += cbUF_SelectedIndexChanged;
            // 
            // cbTamanho
            // 
            cbTamanho.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTamanho.Font = new Font("Segoe UI", 12F);
            cbTamanho.FormattingEnabled = true;
            cbTamanho.Items.AddRange(new object[] { "Grande", "Médio", "Pequeno" });
            cbTamanho.Location = new Point(22, 60);
            cbTamanho.Name = "cbTamanho";
            cbTamanho.Size = new Size(121, 29);
            cbTamanho.TabIndex = 1;
            cbTamanho.SelectedIndexChanged += cbTamanho_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 23F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(386, 21);
            label1.Name = "label1";
            label1.Size = new Size(122, 36);
            label1.TabIndex = 3;
            label1.Text = "Frete de";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 30F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(376, 43);
            label2.Name = "label2";
            label2.Size = new Size(194, 46);
            label2.TabIndex = 4;
            label2.Text = "Mudanças";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.image_removebg_preview__3_;
            pictureBox1.Location = new Point(564, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(107, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(11, 19);
            label3.Name = "label3";
            label3.Size = new Size(111, 21);
            label3.TabIndex = 6;
            label3.Text = "Selecione a UF";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(26, 37);
            label4.Name = "label4";
            label4.Size = new Size(85, 21);
            label4.TabIndex = 7;
            label4.Text = "de destino:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbUF);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(188, 127);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(140, 100);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(cbTamanho);
            groupBox2.Location = new Point(475, 127);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(162, 100);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(15, 19);
            label5.Name = "label5";
            label5.Size = new Size(141, 21);
            label5.TabIndex = 0;
            label5.Text = "Escolha o tamanho";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(33, 37);
            label6.Name = "label6";
            label6.Size = new Size(103, 21);
            label6.TabIndex = 1;
            label6.Text = "do caminhão:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.image_removebg_preview__5_;
            pictureBox2.Location = new Point(81, 127);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(101, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.image_removebg_preview__6_;
            pictureBox3.Location = new Point(365, 130);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(104, 97);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 13;
            pictureBox3.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(cbAjudante);
            groupBox3.Controls.Add(label10);
            groupBox3.Location = new Point(334, 279);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(162, 100);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(20, 19);
            label9.Name = "label9";
            label9.Size = new Size(122, 21);
            label9.TabIndex = 0;
            label9.Text = "Escolha quantos";
            // 
            // cbAjudante
            // 
            cbAjudante.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAjudante.Font = new Font("Segoe UI", 12F);
            cbAjudante.FormattingEnabled = true;
            cbAjudante.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34", "35", "36", "37", "38", "39", "40" });
            cbAjudante.Location = new Point(21, 60);
            cbAjudante.Name = "cbAjudante";
            cbAjudante.Size = new Size(121, 29);
            cbAjudante.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(46, 36);
            label10.Name = "label10";
            label10.Size = new Size(77, 21);
            label10.TabIndex = 1;
            label10.Text = "ajudantes";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.image_removebg_preview__7_;
            pictureBox4.Location = new Point(202, 270);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(128, 122);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 12F);
            lblResultado.Location = new Point(163, 331);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(13, 21);
            lblResultado.TabIndex = 17;
            lblResultado.Text = ".";
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 15F);
            btnCalcular.Location = new Point(234, 434);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(129, 49);
            btnCalcular.TabIndex = 18;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblAjudantes
            // 
            lblAjudantes.AutoSize = true;
            lblAjudantes.Font = new Font("Segoe UI", 10F);
            lblAjudantes.Location = new Point(147, 246);
            lblAjudantes.Name = "lblAjudantes";
            lblAjudantes.Size = new Size(45, 19);
            lblAjudantes.TabIndex = 15;
            lblAjudantes.Text = "label8";
            // 
            // lblCaminhaoPreco
            // 
            lblCaminhaoPreco.AutoSize = true;
            lblCaminhaoPreco.Font = new Font("Segoe UI", 10F);
            lblCaminhaoPreco.Location = new Point(165, 212);
            lblCaminhaoPreco.Name = "lblCaminhaoPreco";
            lblCaminhaoPreco.Size = new Size(45, 19);
            lblCaminhaoPreco.TabIndex = 12;
            lblCaminhaoPreco.Text = "label7";
            // 
            // lblUfTaxa
            // 
            lblUfTaxa.AutoSize = true;
            lblUfTaxa.Font = new Font("Segoe UI", 10F);
            lblUfTaxa.Location = new Point(163, 179);
            lblUfTaxa.Name = "lblUfTaxa";
            lblUfTaxa.Size = new Size(45, 19);
            lblUfTaxa.TabIndex = 9;
            lblUfTaxa.Text = "label5";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 23F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(144, 95);
            label7.Name = "label7";
            label7.Size = new Size(104, 36);
            label7.TabIndex = 19;
            label7.Text = "gerado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 30F, FontStyle.Bold | FontStyle.Italic);
            label8.Location = new Point(53, 61);
            label8.Name = "label8";
            label8.Size = new Size(207, 46);
            label8.TabIndex = 20;
            label8.Text = "Orçamento";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.image_removebg_preview__8_;
            pictureBox5.Location = new Point(710, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(232, 182);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 21;
            pictureBox5.TabStop = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(23, 179);
            label11.Name = "label11";
            label11.Size = new Size(134, 20);
            label11.TabIndex = 22;
            label11.Text = "Taxa de transporte:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(lblResultado);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(lblAjudantes);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(lblUfTaxa);
            groupBox4.Controls.Add(lblCaminhaoPreco);
            groupBox4.Location = new Point(671, 120);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(295, 363);
            groupBox4.TabIndex = 23;
            groupBox4.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(97, 329);
            label14.Name = "label14";
            label14.Size = new Size(60, 25);
            label14.TabIndex = 25;
            label14.Text = "Total:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(25, 245);
            label13.Name = "label13";
            label13.Size = new Size(113, 20);
            label13.TabIndex = 24;
            label13.Text = "Qntd ajudantes:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(23, 211);
            label12.Name = "label12";
            label12.Size = new Size(140, 20);
            label12.TabIndex = 23;
            label12.Text = "Tamanho escolhido:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.ForeColor = Color.FromArgb(255, 128, 0);
            label15.Location = new Point(335, 380);
            label15.Name = "label15";
            label15.Size = new Size(168, 15);
            label15.TabIndex = 24;
            label15.Text = "Cada ajudante cobra R$200,00!";
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 15F);
            btnLimpar.Location = new Point(376, 434);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(129, 49);
            btnLimpar.TabIndex = 25;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(978, 543);
            Controls.Add(btnLimpar);
            Controls.Add(label15);
            Controls.Add(pictureBox5);
            Controls.Add(btnCalcular);
            Controls.Add(pictureBox4);
            Controls.Add(groupBox3);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox4);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbUF;
        private ComboBox cbTamanho;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label5;
        private PictureBox pictureBox2;
        private Label label6;
        private PictureBox pictureBox3;
        private GroupBox groupBox3;
        private Label label9;
        private Label label10;
        private ComboBox cbAjudante;
        private PictureBox pictureBox4;
        private Label lblResultado;
        private Button btnCalcular;
        private Label lblAjudantes;
        private Label lblCaminhaoPreco;
        private Label lblUfTaxa;
        private Label label7;
        private Label label8;
        private PictureBox pictureBox5;
        private Label label11;
        private GroupBox groupBox4;
        private Label label12;
        private Label label14;
        private Label label13;
        private Label label15;
        private Button btnLimpar;
    }
}
