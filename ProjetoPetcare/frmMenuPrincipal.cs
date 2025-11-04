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
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCadCliente_Click(object sender, EventArgs e)
        {
            frmCadastroCliente abrido = new frmCadastroCliente();
            abrido.Show();
            this.Hide();
        }

        private void frmCadAnimal_Click(object sender, EventArgs e)
        {
            frmCadastroAnimal abrido = new frmCadastroAnimal();
            abrido.Show();
            this.Hide();
        }

        private void btnCadVeterinario_Click(object sender, EventArgs e)
        {
            frmCadastroVeterinario abrido = new frmCadastroVeterinario();
            abrido.Show();
            this.Hide();
        }
    }
}
