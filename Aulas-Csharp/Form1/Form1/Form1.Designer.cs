namespace Form1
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
            lblComboBox = new Label();
            groupBox1 = new GroupBox();
            lblCombo = new Label();
            cbNomes = new ComboBox();
            groupBox2 = new GroupBox();
            lblRadioButton = new Label();
            rbFeminino = new RadioButton();
            rbMasculino = new RadioButton();
            groupBox3 = new GroupBox();
            lblCheckBox = new Label();
            ckPreto = new CheckBox();
            ckBranco = new CheckBox();
            groupBox4 = new GroupBox();
            lblDateTime = new Label();
            dtCalendario = new DateTimePicker();
            groupBox5 = new GroupBox();
            lblMascara = new Label();
            btnExibir = new Button();
            txtCPF = new MaskedTextBox();
            groupBox6 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox7 = new GroupBox();
            lblTimer = new Label();
            groupBox8 = new GroupBox();
            btnEnviar = new Button();
            txtMensagem = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblData = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblHora = new ToolStripStatusLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblComboBox
            // 
            lblComboBox.AutoSize = true;
            lblComboBox.Location = new Point(189, 18);
            lblComboBox.Name = "lblComboBox";
            lblComboBox.Size = new Size(175, 21);
            lblComboBox.TabIndex = 0;
            lblComboBox.Text = "Ferramentas da ToolBox";
            lblComboBox.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblCombo);
            groupBox1.Controls.Add(cbNomes);
            groupBox1.Location = new Point(52, 42);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "ComboBox";
            // 
            // lblCombo
            // 
            lblCombo.AutoSize = true;
            lblCombo.Location = new Point(6, 60);
            lblCombo.Name = "lblCombo";
            lblCombo.Size = new Size(52, 21);
            lblCombo.TabIndex = 1;
            lblCombo.Text = "label2";
            // 
            // cbNomes
            // 
            cbNomes.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNomes.FormattingEnabled = true;
            cbNomes.Items.AddRange(new object[] { "Ana", "Bruno", "Carlos", "Daniel", "Fabiana", "Thaís" });
            cbNomes.Location = new Point(6, 28);
            cbNomes.Name = "cbNomes";
            cbNomes.Size = new Size(188, 29);
            cbNomes.TabIndex = 0;
            cbNomes.SelectedIndexChanged += cbNomes_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblRadioButton);
            groupBox2.Controls.Add(rbFeminino);
            groupBox2.Controls.Add(rbMasculino);
            groupBox2.Location = new Point(52, 173);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 100);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "RadioButton";
            // 
            // lblRadioButton
            // 
            lblRadioButton.AutoSize = true;
            lblRadioButton.Location = new Point(6, 76);
            lblRadioButton.Name = "lblRadioButton";
            lblRadioButton.Size = new Size(52, 21);
            lblRadioButton.TabIndex = 2;
            lblRadioButton.Text = "label3";
            // 
            // rbFeminino
            // 
            rbFeminino.AutoSize = true;
            rbFeminino.Location = new Point(6, 49);
            rbFeminino.Name = "rbFeminino";
            rbFeminino.Size = new Size(93, 25);
            rbFeminino.TabIndex = 1;
            rbFeminino.Text = "Feminino";
            rbFeminino.UseVisualStyleBackColor = true;
            rbFeminino.CheckedChanged += rbFeminino_CheckedChanged;
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(6, 28);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(99, 25);
            rbMasculino.TabIndex = 0;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            rbMasculino.CheckedChanged += rbMasculino_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblCheckBox);
            groupBox3.Controls.Add(ckPreto);
            groupBox3.Controls.Add(ckBranco);
            groupBox3.Location = new Point(52, 308);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 100);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "CheckBox";
            // 
            // lblCheckBox
            // 
            lblCheckBox.AutoSize = true;
            lblCheckBox.Location = new Point(6, 76);
            lblCheckBox.Name = "lblCheckBox";
            lblCheckBox.Size = new Size(52, 21);
            lblCheckBox.TabIndex = 2;
            lblCheckBox.Text = "label4";
            // 
            // ckPreto
            // 
            ckPreto.AutoSize = true;
            ckPreto.Location = new Point(6, 48);
            ckPreto.Name = "ckPreto";
            ckPreto.Size = new Size(66, 25);
            ckPreto.TabIndex = 1;
            ckPreto.Text = "Preto";
            ckPreto.UseVisualStyleBackColor = true;
            ckPreto.CheckedChanged += ckPreto_CheckedChanged;
            // 
            // ckBranco
            // 
            ckBranco.AutoSize = true;
            ckBranco.Location = new Point(6, 28);
            ckBranco.Name = "ckBranco";
            ckBranco.Size = new Size(77, 25);
            ckBranco.TabIndex = 0;
            ckBranco.Text = "Branco";
            ckBranco.UseVisualStyleBackColor = true;
            ckBranco.CheckedChanged += ckBranco_CheckedChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblDateTime);
            groupBox4.Controls.Add(dtCalendario);
            groupBox4.Location = new Point(52, 441);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(208, 100);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "DateTimePicker";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Location = new Point(6, 60);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(52, 21);
            lblDateTime.TabIndex = 1;
            lblDateTime.Text = "label5";
            lblDateTime.Click += lblDateTime_Click;
            // 
            // dtCalendario
            // 
            dtCalendario.Format = DateTimePickerFormat.Short;
            dtCalendario.Location = new Point(6, 28);
            dtCalendario.Name = "dtCalendario";
            dtCalendario.Size = new Size(103, 29);
            dtCalendario.TabIndex = 0;
            dtCalendario.ValueChanged += dtCalendario_ValueChanged;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lblMascara);
            groupBox5.Controls.Add(btnExibir);
            groupBox5.Controls.Add(txtCPF);
            groupBox5.Location = new Point(314, 42);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(225, 100);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "MaskedTextBox";
            // 
            // lblMascara
            // 
            lblMascara.AutoSize = true;
            lblMascara.Location = new Point(7, 60);
            lblMascara.Name = "lblMascara";
            lblMascara.Size = new Size(52, 21);
            lblMascara.TabIndex = 2;
            lblMascara.Text = "label6";
            // 
            // btnExibir
            // 
            btnExibir.Location = new Point(127, 21);
            btnExibir.Name = "btnExibir";
            btnExibir.Size = new Size(80, 34);
            btnExibir.TabIndex = 1;
            btnExibir.Text = "Exibir";
            btnExibir.UseVisualStyleBackColor = true;
            btnExibir.Click += btnExibir_Click;
            // 
            // txtCPF
            // 
            txtCPF.Location = new Point(7, 25);
            txtCPF.Mask = "000,000,000-00";
            txtCPF.Name = "txtCPF";
            txtCPF.Size = new Size(109, 29);
            txtCPF.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(pictureBox1);
            groupBox6.Location = new Point(314, 148);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(207, 202);
            groupBox6.TabIndex = 6;
            groupBox6.TabStop = false;
            groupBox6.Text = "PictureBox";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(201, 196);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(lblTimer);
            groupBox7.Location = new Point(314, 356);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(200, 52);
            groupBox7.TabIndex = 7;
            groupBox7.TabStop = false;
            groupBox7.Text = "Timer";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTimer.Location = new Point(63, 24);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(65, 25);
            lblTimer.TabIndex = 0;
            lblTimer.Text = "label7";
            lblTimer.Click += lblTimer_Click;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(btnEnviar);
            groupBox8.Controls.Add(txtMensagem);
            groupBox8.Location = new Point(314, 450);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(200, 100);
            groupBox8.TabIndex = 8;
            groupBox8.TabStop = false;
            groupBox8.Text = "MessageBox";
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(7, 64);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(79, 30);
            btnEnviar.TabIndex = 1;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // txtMensagem
            // 
            txtMensagem.Location = new Point(7, 29);
            txtMensagem.Name = "txtMensagem";
            txtMensagem.Size = new Size(100, 29);
            txtMensagem.TabIndex = 0;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lblData, toolStripStatusLabel2, lblHora });
            statusStrip1.Location = new Point(0, 608);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(602, 22);
            statusStrip1.TabIndex = 9;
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
            lblData.Click += lblData_Click;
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
            lblHora.Click += lblHora_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(602, 630);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox8);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblComboBox);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ferramentas da ToolBox";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblComboBox;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label lblCombo;
        private ComboBox cbNomes;
        private RadioButton rbFeminino;
        private RadioButton rbMasculino;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private Label lblRadioButton;
        private Label lblCheckBox;
        private CheckBox ckPreto;
        private CheckBox ckBranco;
        private Label lblDateTime;
        private DateTimePicker dtCalendario;
        private Label lblMascara;
        private Button btnExibir;
        private MaskedTextBox txtCPF;
        private Label lblTimer;
        private Button btnEnviar;
        private TextBox txtMensagem;
        private System.Windows.Forms.Timer timer1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblData;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblHora;
        private PictureBox pictureBox1;
    }
}
