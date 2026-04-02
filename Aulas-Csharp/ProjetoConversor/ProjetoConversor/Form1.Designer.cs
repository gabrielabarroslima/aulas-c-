namespace ProjetoConversor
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
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            label3 = new Label();
            txtTemp = new TextBox();
            rbCF = new RadioButton();
            rbFC = new RadioButton();
            btnCalcular = new Button();
            btnLimpar = new Button();
            pictureBox4 = new PictureBox();
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.image_removebg_preview__1_;
            pictureBox1.Location = new Point(16, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(127, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.image_removebg_preview__1_;
            pictureBox2.Location = new Point(134, 54);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(97, 42);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Banner Semibold", 20F, FontStyle.Bold);
            label1.Location = new Point(11, 74);
            label1.Name = "label1";
            label1.Size = new Size(132, 39);
            label1.TabIndex = 2;
            label1.Text = "Converta a";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Banner Semibold", 25F);
            label2.Location = new Point(37, 99);
            label2.Name = "label2";
            label2.Size = new Size(207, 49);
            label2.TabIndex = 3;
            label2.Text = "Temperatura!";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.image_removebg_preview__2_;
            pictureBox3.Location = new Point(216, -58);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(249, 206);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label3.Location = new Point(88, 169);
            label3.Name = "label3";
            label3.Size = new Size(235, 28);
            label3.TabIndex = 5;
            label3.Text = "Informe a Temperatura:";
            // 
            // txtTemp
            // 
            txtTemp.Location = new Point(100, 200);
            txtTemp.Name = "txtTemp";
            txtTemp.Size = new Size(207, 29);
            txtTemp.TabIndex = 6;
            // 
            // rbCF
            // 
            rbCF.AutoSize = true;
            rbCF.Font = new Font("Segoe UI", 15F);
            rbCF.Location = new Point(100, 236);
            rbCF.Name = "rbCF";
            rbCF.Size = new Size(212, 32);
            rbCF.TabIndex = 7;
            rbCF.TabStop = true;
            rbCF.Text = "Celsius -> Fahrenheit";
            rbCF.UseVisualStyleBackColor = true;
            // 
            // rbFC
            // 
            rbFC.AutoSize = true;
            rbFC.Font = new Font("Segoe UI", 15F);
            rbFC.Location = new Point(100, 263);
            rbFC.Name = "rbFC";
            rbFC.Size = new Size(212, 32);
            rbFC.TabIndex = 8;
            rbFC.TabStop = true;
            rbFC.Text = "Fahrenheit -> Celsius";
            rbFC.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(100, 301);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(97, 41);
            btnCalcular.TabIndex = 9;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(203, 299);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(97, 44);
            btnLimpar.TabIndex = 10;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click_1;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.image_removebg_preview;
            pictureBox4.Location = new Point(-22, 181);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(142, 162);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblResultado.Location = new Point(149, 370);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(70, 28);
            lblResultado.TabIndex = 12;
            lblResultado.Text = "label4";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(363, 421);
            Controls.Add(lblResultado);
            Controls.Add(btnLimpar);
            Controls.Add(btnCalcular);
            Controls.Add(rbFC);
            Controls.Add(rbCF);
            Controls.Add(txtTemp);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Conversor de Temperatura";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox3;
        private Label label3;
        private TextBox txtTemp;
        private RadioButton rbCF;
        private RadioButton rbFC;
        private Button btnCalcular;
        private Button btnLimpar;
        private PictureBox pictureBox4;
        private Label lblResultado;
    }
}
