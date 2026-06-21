using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.BLL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmLicencas : Form
    {
        private LicencaBLL licencaBLL = new LicencaBLL();
        private PedidoBLL pedidoBLL = new PedidoBLL();
        private int idSelecionado = 0;

        public FrmLicencas()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
            CarregarPedidos();
            CarregarDados();
        }

        private void CarregarPedidos()
        {
            try
            {
                cmbPedido.DataSource = pedidoBLL.ConsultarEstado();
                cmbPedido.DisplayMember = "descricao";
                cmbPedido.ValueMember = "id_pedido";
            }
            catch { }
        }

        private void CarregarDados()
        {
            try { dgvLicencas.DataSource = licencaBLL.ConsultarTodas(); } catch { }
        }

        private void BtnEmitir_Click(object sender, EventArgs e)
        {
            try
            {
                Licenca lic = new Licenca
                {
                    IdPedido = Convert.ToInt32(cmbPedido.SelectedValue),
                    NumeroLicenca = txtNumero.Text,
                    TipoLicenca = cmbTipo.SelectedItem.ToString(),
                    DataEmissao = dtpEmissao.Value,
                    DataValidade = dtpValidade.Value
                };
                licencaBLL.Emitir(lic);
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnValidar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                licencaBLL.Validar(idSelecionado, Convert.ToDateTime(dgvLicencas.SelectedRows[0].Cells["data_validade"].Value));
                MessageBox.Show("Validação concluída.");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); CarregarDados(); }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            licencaBLL.Cancelar(idSelecionado); CarregarDados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Licenca lic = new Licenca
                {
                    IdLicenca = idSelecionado,
                    IdPedido = Convert.ToInt32(cmbPedido.SelectedValue),
                    NumeroLicenca = txtNumero.Text,
                    TipoLicenca = cmbTipo.SelectedItem.ToString(),
                    DataEmissao = dtpEmissao.Value,
                    DataValidade = dtpValidade.Value,
                    Estado = dgvLicencas.SelectedRows[0].Cells["estado"].Value.ToString()
                };
                licencaBLL.Actualizar(lic);
                MessageBox.Show("Licença actualizada!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar esta licença?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    licencaBLL.Eliminar(idSelecionado);
                    MessageBox.Show("Licença eliminada!");
                    CarregarDados();
                    idSelecionado = 0;
                    txtNumero.Clear();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvLicencas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLicencas.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_licenca"].Value);
                cmbPedido.SelectedValue = Convert.ToInt32(row.Cells["id_pedido"].Value);
                txtNumero.Text = row.Cells["numero_licenca"].Value.ToString();
                string tipo = row.Cells["tipo_licenca"].Value.ToString();
                int idx = cmbTipo.FindStringExact(tipo);
                if (idx >= 0) cmbTipo.SelectedIndex = idx;
                
                dtpEmissao.Value = Convert.ToDateTime(row.Cells["data_emissao"].Value);
                dtpValidade.Value = Convert.ToDateTime(row.Cells["data_validade"].Value);
            }
        }
    }
}
