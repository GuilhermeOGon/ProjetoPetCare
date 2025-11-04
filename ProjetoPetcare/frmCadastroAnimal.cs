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
    public partial class frmCadastroAnimal : Form
    {
        public frmCadastroAnimal()
        {
            InitializeComponent();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal abrido = new frmMenuPrincipal();
            abrido.Show();
            this.Hide();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtDetalhe.Clear();
            txtID.Clear();
            txtNome.Clear();
            txtPeso.Clear();
            cbbCor.ResetText();
        }
    }
}
