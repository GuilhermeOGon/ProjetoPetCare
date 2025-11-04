using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoPetcare
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnentrar_Click(object sender, EventArgs e)
        {
            string usuario = txtusuario.Text;
            int senha = Convert.ToInt32(txtsenha.Text);

            if(usuario == "admin" && senha == 123)
            {
                frmMenuPrincipal abrido = new frmMenuPrincipal();
                abrido.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtsenha.Clear();
            txtusuario.Clear();
        }
    }
}
