namespace PROJETOSFORMSMEDIA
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
            label1 = new Label();
            txtNota1 = new TextBox();
            txtNota2 = new TextBox();
            txtNota3 = new TextBox();
            txtNota4 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnCalcular = new Button();
            btnLimpar = new Button();
            label6 = new Label();
            label7 = new Label();
            lblResultado = new Label();
            label9 = new Label();
            lblSituacao = new Label();
            groupBox1 = new GroupBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(117, 29);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(188, 28);
            label1.TabIndex = 0;
            label1.Text = "MÉDIA DO ALUNO";
            // 
            // txtNota1
            // 
            txtNota1.Location = new Point(185, 89);
            txtNota1.Margin = new Padding(4);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(120, 34);
            txtNota1.TabIndex = 1;
            txtNota1.TextChanged += txtNota1_TextChanged;
            // 
            // txtNota2
            // 
            txtNota2.Location = new Point(185, 131);
            txtNota2.Margin = new Padding(4);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(120, 34);
            txtNota2.TabIndex = 2;
            txtNota2.TextChanged += txtNota2_TextChanged;
            // 
            // txtNota3
            // 
            txtNota3.Location = new Point(185, 178);
            txtNota3.Margin = new Padding(4);
            txtNota3.Name = "txtNota3";
            txtNota3.Size = new Size(120, 34);
            txtNota3.TabIndex = 3;
            txtNota3.TextChanged += txtNota3_TextChanged;
            // 
            // txtNota4
            // 
            txtNota4.Location = new Point(185, 225);
            txtNota4.Margin = new Padding(4);
            txtNota4.Name = "txtNota4";
            txtNota4.Size = new Size(120, 34);
            txtNota4.TabIndex = 4;
            txtNota4.TextChanged += txtNota4_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            label2.Location = new Point(100, 93);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(65, 21);
            label2.TabIndex = 5;
            label2.Text = "Nota 1: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            label3.Location = new Point(100, 135);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(65, 21);
            label3.TabIndex = 6;
            label3.Text = "Nota 2: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            label4.Location = new Point(100, 182);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(65, 21);
            label4.TabIndex = 7;
            label4.Text = "Nota 3: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            label5.Location = new Point(100, 229);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(65, 21);
            label5.TabIndex = 8;
            label5.Text = "Nota 4: ";
            // 
            // btnCalcular
            // 
            btnCalcular.ForeColor = Color.CornflowerBlue;
            btnCalcular.Location = new Point(86, 278);
            btnCalcular.Margin = new Padding(4);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(112, 72);
            btnCalcular.TabIndex = 9;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.ForeColor = Color.CornflowerBlue;
            btnLimpar.Location = new Point(207, 278);
            btnLimpar.Margin = new Padding(4);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(112, 72);
            btnLimpar.TabIndex = 10;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(138, 57);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(143, 28);
            label6.TabIndex = 11;
            label6.Text = "Insira as notas: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(100, 386);
            label7.Name = "label7";
            label7.Size = new Size(133, 28);
            label7.TabIndex = 12;
            label7.Text = "O resultado é:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblResultado.Location = new Point(232, 386);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(70, 28);
            lblResultado.TabIndex = 13;
            lblResultado.Text = "label8";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(100, 414);
            label9.Name = "label9";
            label9.Size = new Size(91, 28);
            label9.TabIndex = 14;
            label9.Text = "Situação:";
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblSituacao.Location = new Point(185, 414);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(82, 28);
            lblSituacao.TabIndex = 15;
            lblSituacao.Text = "label10";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(12, 462);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(10, 10);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(409, 484);
            Controls.Add(groupBox1);
            Controls.Add(lblSituacao);
            Controls.Add(label9);
            Controls.Add(lblResultado);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnLimpar);
            Controls.Add(btnCalcular);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNota4);
            Controls.Add(txtNota3);
            Controls.Add(txtNota2);
            Controls.Add(txtNota1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 15F);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNota1;
        private TextBox txtNota2;
        private TextBox txtNota3;
        private TextBox txtNota4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCalcular;
        private Button btnLimpar;
        private Label label6;
        private Label label7;
        private Label lblResultado;
        private Label label9;
        private Label lblSituacao;
        private GroupBox groupBox1;
    }
}
