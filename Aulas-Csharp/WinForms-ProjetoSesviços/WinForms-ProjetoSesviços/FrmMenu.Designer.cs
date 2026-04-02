namespace WinForms_ProjetoSesviços
{
    partial class FrmMenu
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
            btnSistema = new Button();
            SuspendLayout();
            // 
            // btnSistema
            // 
            btnSistema.Location = new Point(192, 176);
            btnSistema.Name = "btnSistema";
            btnSistema.Size = new Size(362, 100);
            btnSistema.TabIndex = 0;
            btnSistema.Text = "SISTEMA ORÇAMENTO";
            btnSistema.UseVisualStyleBackColor = true;
            btnSistema.Click += btnSistema_Click;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(733, 466);
            Controls.Add(btnSistema);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SISTEMA ORÇAMENTOS - SERVIÇOS";
            ResumeLayout(false);
        }

        #endregion

        private Button btnSistema;
    }
}