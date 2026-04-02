namespace WinForms_ProjetoSesviços
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnLogin = new Button();
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            lblLinkCadastro = new LinkLabel();
            lblLinkSenha = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Source Code Pro Black", 30F);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(331, 80);
            label1.Name = "label1";
            label1.Size = new Size(142, 50);
            label1.TabIndex = 0;
            label1.Text = "LOGIN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Source Code Pro Black", 17F);
            label2.ForeColor = Color.GhostWhite;
            label2.Location = new Point(197, 131);
            label2.Name = "label2";
            label2.Size = new Size(125, 29);
            label2.TabIndex = 1;
            label2.Text = "Usuário:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.FlatStyle = FlatStyle.Popup;
            label3.Font = new Font("Source Code Pro Black", 17F);
            label3.ForeColor = Color.GhostWhite;
            label3.Location = new Point(197, 187);
            label3.Name = "label3";
            label3.Size = new Size(125, 29);
            label3.TabIndex = 2;
            label3.Text = "  Senha:";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(316, 255);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(177, 56);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(316, 133);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(234, 29);
            txtUsuario.TabIndex = 4;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(316, 187);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(234, 29);
            txtSenha.TabIndex = 5;
            // 
            // lblLinkCadastro
            // 
            lblLinkCadastro.AutoSize = true;
            lblLinkCadastro.BackColor = Color.Transparent;
            lblLinkCadastro.ForeColor = Color.Cyan;
            lblLinkCadastro.LinkColor = Color.Fuchsia;
            lblLinkCadastro.Location = new Point(316, 314);
            lblLinkCadastro.Name = "lblLinkCadastro";
            lblLinkCadastro.Size = new Size(77, 21);
            lblLinkCadastro.TabIndex = 6;
            lblLinkCadastro.TabStop = true;
            lblLinkCadastro.Text = "Cadastrar";
            // 
            // lblLinkSenha
            // 
            lblLinkSenha.AutoSize = true;
            lblLinkSenha.BackColor = Color.Transparent;
            lblLinkSenha.LinkColor = Color.Magenta;
            lblLinkSenha.Location = new Point(411, 219);
            lblLinkSenha.Name = "lblLinkSenha";
            lblLinkSenha.Size = new Size(139, 21);
            lblLinkSenha.TabIndex = 7;
            lblLinkSenha.TabStop = true;
            lblLinkSenha.Text = "Esqueceu a senha?";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.imgfundo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(763, 444);
            Controls.Add(lblLinkSenha);
            Controls.Add(lblLinkCadastro);
            Controls.Add(txtSenha);
            Controls.Add(txtUsuario);
            Controls.Add(btnLogin);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnLogin;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private LinkLabel lblLinkCadastro;
        private LinkLabel lblLinkSenha;
    }
}