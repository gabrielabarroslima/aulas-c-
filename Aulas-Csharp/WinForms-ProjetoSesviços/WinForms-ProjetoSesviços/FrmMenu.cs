using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms_ProjetoSesviços
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void btnSistema_Click(object sender, EventArgs e)
        {
           Form1 form1 = new Form1();
            this.Hide(); //ocukta a tela
            form1.ShowDialog();
            // .Show() permite abrir várias janelas 
            //.ShowDialog() permite abrir apenas a janela em questão, e não voltar ao menu sem ter fechado.
        }
    }
}
