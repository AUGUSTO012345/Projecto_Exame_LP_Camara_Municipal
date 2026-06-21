using System;
using System.Windows.Forms;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(Form frm)
        {
            frm.MdiParent = this;
            frm.Show();
        }

        private void MenuMunicipe_Click(object sender, EventArgs e) => AbrirFormulario(new FrmMunicipes());
        private void MenuPedido_Click(object sender, EventArgs e) => AbrirFormulario(new FrmPedidos());
        private void MenuLicenca_Click(object sender, EventArgs e) => AbrirFormulario(new FrmLicencas());
        private void MenuTaxa_Click(object sender, EventArgs e) => AbrirFormulario(new FrmTaxas());
        private void MenuReclamacao_Click(object sender, EventArgs e) => AbrirFormulario(new FrmReclamacoes());
        private void MenuServico_Click(object sender, EventArgs e) => AbrirFormulario(new FrmServicos());
        private void MenuRelatorio_Click(object sender, EventArgs e) => AbrirFormulario(new FrmRelatorios());
    }
}
