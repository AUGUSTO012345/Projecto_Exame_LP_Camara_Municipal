using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.BLL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmPedidos : Form
    {
        private PedidoBLL pedidoBLL = new PedidoBLL();
        private MunicipeBLL municipeBLL = new MunicipeBLL();
        private int idSelecionado = 0;

        public FrmPedidos()
        {
            InitializeComponent();
            CarregarMunicipes();
            CarregarDados();
        }

        private void CarregarMunicipes()
        {
            try
            {
                cmbMunicipe.DataSource = municipeBLL.ListarTodos();
            }
            catch { }
        }

        private void CarregarDados()
        {
            try { dgvPedidos.DataSource = pedidoBLL.ConsultarEstado(); } catch { }
        }

        private void BtnSubmeter_Click(object sender, EventArgs e)
        {
            try
            {
                Pedido p = new Pedido
                {
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Descricao = txtDescricao.Text
                };
                pedidoBLL.Submeter(p);
                MessageBox.Show("Pedido submetido!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAprovar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try { pedidoBLL.Aprovar(idSelecionado); CarregarDados(); } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnRejeitar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try { pedidoBLL.Rejeitar(idSelecionado); CarregarDados(); } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Pedido p = new Pedido
                {
                    Id = idSelecionado,
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Descricao = txtDescricao.Text,
                    Estado = "Submetido" // Ou manter o estado atual se estivermos a ler a partir da grelha
                };
                pedidoBLL.Actualizar(p);
                MessageBox.Show("Pedido actualizado!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar este pedido?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    pedidoBLL.Eliminar(idSelecionado);
                    MessageBox.Show("Pedido eliminado!");
                    CarregarDados();
                    idSelecionado = 0;
                    txtDescricao.Clear();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPedidos.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_pedido"].Value);
                txtDescricao.Text = row.Cells["descricao"].Value.ToString();
                // Tentar selecionar o município correspondente na ComboBox
                string nomeMunicipe = row.Cells["Municipe"].Value.ToString();
                int idx = cmbMunicipe.FindStringExact(nomeMunicipe);
                if (idx >= 0) cmbMunicipe.SelectedIndex = idx;
            }
        }
    }
}
