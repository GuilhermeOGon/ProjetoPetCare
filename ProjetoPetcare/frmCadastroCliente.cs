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
    public partial class frmCadastroCliente : Form
    {
        public frmCadastroCliente()
        {
            InitializeComponent();
            DesativaCampos();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal abrido = new frmMenuPrincipal();
            abrido.Show();
            this.Hide();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtcodigo.Clear();
            txtidade.Clear();
            txtnome.Clear();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            txtcodigo.Enabled = true;
            txtidade.Enabled = true;
            txtnome.Enabled = true;
        }

        public void DesativaCampos()
        {
            txtcodigo.Enabled = false;
            txtidade.Enabled = false;
            txtnome.Enabled = false;
        }
    }
}
