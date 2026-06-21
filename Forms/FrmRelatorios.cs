using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.DAL;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmRelatorios : Form
    {
        private PedidoDAL pedidoDAL = new PedidoDAL();
        private LicencaDAL licencaDAL = new LicencaDAL();
        private TaxaDAL taxaDAL = new TaxaDAL();

        public FrmRelatorios()
        {
            InitializeComponent();
            cmbTipoRelatorio.SelectedIndex = 0;
        }

        private void BtnGerar_Click(object sender, EventArgs e)
        {
            try
            {
                switch (cmbTipoRelatorio.SelectedIndex)
                {
                    case 0:
                        dgvRelatorio.DataSource = pedidoDAL.ListarTodos();
                        break;
                    case 1:
                        dgvRelatorio.DataSource = licencaDAL.ListarTodas();
                        break;
                    case 2:
                        dgvRelatorio.DataSource = taxaDAL.ConsultarDivida();
                        break;
                    case 3:
                        dgvRelatorio.DataSource = taxaDAL.ListarTodas();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message);
            }
        }
    }
}
