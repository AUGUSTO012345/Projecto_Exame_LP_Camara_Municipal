using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.BLL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmTaxas : Form
    {
        private TaxaBLL taxaBLL = new TaxaBLL();
        private PedidoBLL pedidoBLL = new PedidoBLL();
        private int idSelecionado = 0;

        public FrmTaxas()
        {
            InitializeComponent();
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
            try { dgvTaxas.DataSource = taxaBLL.ListarTodas(); } catch { }
        }

        private void BtnGerar_Click(object sender, EventArgs e)
        {
            try
            {
                Taxa t = new Taxa
                {
                    IdPedido = Convert.ToInt32(cmbPedido.SelectedValue),
                    Valor = decimal.Parse(txtValor.Text)
                };
                taxaBLL.GerarGuia(t);
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnPagar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            taxaBLL.RegistarPagamento(idSelecionado);
            CarregarDados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Taxa t = new Taxa
                {
                    IdTaxa = idSelecionado,
                    IdPedido = Convert.ToInt32(cmbPedido.SelectedValue),
                    Valor = decimal.Parse(txtValor.Text),
                    EstadoPagamento = dgvTaxas.SelectedRows[0].Cells["estado_pagamento"].Value.ToString()
                };
                var dp = dgvTaxas.SelectedRows[0].Cells["data_pagamento"].Value;
                if (dp != DBNull.Value && dp != null)
                {
                    t.DataPagamento = Convert.ToDateTime(dp);
                }
                taxaBLL.Actualizar(t);
                MessageBox.Show("Taxa actualizada!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar esta taxa?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    taxaBLL.Eliminar(idSelecionado);
                    MessageBox.Show("Taxa eliminada!");
                    CarregarDados();
                    idSelecionado = 0;
                    txtValor.Clear();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvTaxas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTaxas.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_taxa"].Value);
                cmbPedido.SelectedValue = Convert.ToInt32(row.Cells["id_pedido"].Value);
                txtValor.Text = row.Cells["valor"].Value.ToString();
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
