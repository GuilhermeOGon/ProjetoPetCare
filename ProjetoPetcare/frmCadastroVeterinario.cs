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
    public partial class frmCadastroVeterinario : Form
    {
        public frmCadastroVeterinario()
        {
            InitializeComponent();
            DesativaCampos();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtnome.Clear();
            txtRM.Clear();
            cbbprofissao.ResetText();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal abrido = new frmMenuPrincipal();
            abrido.Show();
            this.Hide();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            txtnome.Enabled = true;
            txtRM.Enabled = true;
            cbbprofissao.Enabled = true;
        }

        public void DesativaCampos()
        {
            txtnome.Enabled = false;
            txtRM.Enabled = false;
            cbbprofissao.Enabled = false;
        }
    }
}
