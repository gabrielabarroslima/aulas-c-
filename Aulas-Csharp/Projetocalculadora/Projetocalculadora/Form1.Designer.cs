namespace Projetocalculadora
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
            label2 = new Label();
            label3 = new Label();
            txtValor1 = new TextBox();
            txtValor2 = new TextBox();
            btnAdicao = new Button();
            btnSub = new Button();
            btnMult = new Button();
            btnDiv = new Button();
            btnLimpar = new Button();
            lblResultado = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(129, 34);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 0;
            label1.Text = "CALCULADORA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.Location = new Point(58, 103);
            label2.Name = "label2";
            label2.Size = new Size(85, 25);
            label2.TabIndex = 1;
            label2.Text = "Valor 1: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.Location = new Point(58, 160);
            label3.Name = "label3";
            label3.Size = new Size(85, 25);
            label3.TabIndex = 2;
            label3.Text = "Valor 2: ";
            // 
            // txtValor1
            // 
            txtValor1.Font = new Font("Segoe UI", 14F);
            txtValor1.Location = new Point(142, 103);
            txtValor1.Name = "txtValor1";
            txtValor1.Size = new Size(181, 32);
            txtValor1.TabIndex = 3;
            // 
            // txtValor2
            // 
            txtValor2.Font = new Font("Segoe UI", 14F);
            txtValor2.Location = new Point(142, 160);
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(181, 32);
            txtValor2.TabIndex = 4;
            // 
            // btnAdicao
            // 
            btnAdicao.Font = new Font("Segoe UI", 15F);
            btnAdicao.Location = new Point(71, 231);
            btnAdicao.Name = "btnAdicao";
            btnAdicao.Size = new Size(45, 41);
            btnAdicao.TabIndex = 5;
            btnAdicao.Text = "+";
            btnAdicao.UseVisualStyleBackColor = true;
            btnAdicao.Click += btnAdicao_Click;
            // 
            // btnSub
            // 
            btnSub.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnSub.Location = new Point(142, 231);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(44, 41);
            btnSub.TabIndex = 6;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // btnMult
            // 
            btnMult.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMult.Location = new Point(213, 232);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(42, 40);
            btnMult.TabIndex = 7;
            btnMult.Text = "x";
            btnMult.UseVisualStyleBackColor = true;
            btnMult.Click += btnMult_Click;
            // 
            // btnDiv
            // 
            btnDiv.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDiv.Location = new Point(288, 231);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(42, 40);
            btnDiv.TabIndex = 8;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnLimpar.ForeColor = SystemColors.ActiveCaptionText;
            btnLimpar.Location = new Point(129, 310);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(133, 38);
            btnLimpar.TabIndex = 9;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblResultado.Location = new Point(207, 371);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(17, 25);
            lblResultado.TabIndex = 10;
            lblResultado.Text = ".";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(91, 375);
            label4.Name = "label4";
            label4.Size = new Size(115, 21);
            label4.TabIndex = 11;
            label4.Text = "O resultado é:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(387, 418);
            Controls.Add(label4);
            Controls.Add(lblResultado);
            Controls.Add(btnLimpar);
            Controls.Add(btnDiv);
            Controls.Add(btnMult);
            Controls.Add(btnSub);
            Controls.Add(btnAdicao);
            Controls.Add(txtValor2);
            Controls.Add(txtValor1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtValor1;
        private TextBox txtValor2;
        private Button btnAdicao;
        private Button btnSub;
        private Button btnMult;
        private Button btnDiv;
        private Button btnLimpar;
        private Label lblResultado;
        private Label label4;
    }
}
