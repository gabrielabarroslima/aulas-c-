namespace PROJETONOTAS2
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
            groupBox1 = new GroupBox();
            txtNota1 = new TextBox();
            txtNota2 = new TextBox();
            txtNota3 = new TextBox();
            txtNota4 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            groupBox2 = new GroupBox();
            lblSituacao = new Label();
            lblResultado = new Label();
            label6 = new Label();
            label5 = new Label();
            label9 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lblDia = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblData = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblHora = new ToolStripStatusLabel();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtNota1);
            groupBox1.Controls.Add(txtNota2);
            groupBox1.Controls.Add(txtNota3);
            groupBox1.Controls.Add(txtNota4);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(14, 59);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(8);
            groupBox1.Size = new Size(498, 127);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "INFORME AS NOTAS:";
            // 
            // txtNota1
            // 
            txtNota1.Location = new Point(109, 33);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(128, 29);
            txtNota1.TabIndex = 1;
            // 
            // txtNota2
            // 
            txtNota2.Location = new Point(347, 36);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(128, 29);
            txtNota2.TabIndex = 2;
            txtNota2.TextChanged += textBox3_TextChanged;
            // 
            // txtNota3
            // 
            txtNota3.Location = new Point(109, 87);
            txtNota3.Name = "txtNota3";
            txtNota3.Size = new Size(128, 29);
            txtNota3.TabIndex = 3;
            // 
            // txtNota4
            // 
            txtNota4.Location = new Point(347, 87);
            txtNota4.Name = "txtNota4";
            txtNota4.Size = new Size(128, 29);
            txtNota4.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.Location = new Point(257, 87);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 3;
            label4.Text = "NOTA 4:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.Location = new Point(257, 32);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 2;
            label3.Text = "NOTA 2:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.Location = new Point(19, 85);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 1;
            label2.Text = "NOTA 3:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(19, 32);
            label1.Name = "label1";
            label1.Size = new Size(84, 25);
            label1.TabIndex = 0;
            label1.Text = "NOTA 1:";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(36, 194);
            button1.Name = "button1";
            button1.Size = new Size(215, 44);
            button1.TabIndex = 1;
            button1.Text = "CALCULAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(257, 194);
            button2.Name = "button2";
            button2.Size = new Size(227, 44);
            button2.TabIndex = 2;
            button2.Text = "LIMPAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblSituacao);
            groupBox2.Controls.Add(lblResultado);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox2.Location = new Point(14, 256);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(498, 55);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "RESULTADO";
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Location = new Point(360, 21);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(57, 21);
            lblSituacao.TabIndex = 11;
            lblSituacao.Text = "label8";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(128, 21);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(57, 21);
            lblResultado.TabIndex = 10;
            lblResultado.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.Location = new Point(243, 18);
            label6.Name = "label6";
            label6.Size = new Size(111, 25);
            label6.TabIndex = 9;
            label6.Text = "SITUAÇÃO:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label5.Location = new Point(54, 18);
            label5.Name = "label5";
            label5.Size = new Size(78, 25);
            label5.TabIndex = 8;
            label5.Text = "MÉDIA:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.Location = new Point(4, 2);
            label9.Name = "label9";
            label9.Size = new Size(154, 21);
            label9.TabIndex = 4;
            label9.Text = "Bem vindo! Hoje é:";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Font = new Font("Segoe UI", 12F);
            lblDia.Location = new Point(4, 23);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(61, 21);
            lblDia.TabIndex = 5;
            lblDia.Text = "label10";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lblData, toolStripStatusLabel2, lblHora });
            statusStrip1.Location = new Point(0, 348);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(526, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(47, 17);
            toolStripStatusLabel1.Text = "Hoje é: ";
            // 
            // lblData
            // 
            lblData.Name = "lblData";
            lblData.Size = new Size(118, 17);
            lblData.Text = "toolStripStatusLabel2";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(46, 17);
            toolStripStatusLabel2.Text = "| E são: ";
            // 
            // lblHora
            // 
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(118, 17);
            lblHora.Text = "toolStripStatusLabel3";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo_SENAC;
            pictureBox1.Location = new Point(342, -31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 99);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(526, 370);
            Controls.Add(pictureBox1);
            Controls.Add(statusStrip1);
            Controls.Add(lblDia);
            Controls.Add(label9);
            Controls.Add(groupBox2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtNota1;
        private TextBox txtNota2;
        private TextBox txtNota3;
        private TextBox txtNota4;
        private Button button1;
        private Button button2;
        private GroupBox groupBox2;
        private Label label5;
        private Label lblSituacao;
        private Label lblResultado;
        private Label label6;
        private Label label9;
        private System.Windows.Forms.Timer timer1;
        private Label lblDia;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblData;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblHora;
        private PictureBox pictureBox1;
    }
}
