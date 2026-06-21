using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmServicos : Form
    {
        private SGCamaraMunicipalGrupo27.BLL.ServicoBLL servicoBLL = new SGCamaraMunicipalGrupo27.BLL.ServicoBLL();
        private SGCamaraMunicipalGrupo27.BLL.MunicipeBLL municipeBLL = new SGCamaraMunicipalGrupo27.BLL.MunicipeBLL();
        private int idSelecionado = 0;

        public FrmServicos()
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
                cmbMunicipe.DisplayMember = "nome";
                cmbMunicipe.ValueMember = "id_municipe";
            }
            catch { }
        }

        private void CarregarDados()
        {
            try { dgvServicos.DataSource = servicoBLL.Consultar(); } catch { }
        }

        private void BtnAgendar_Click(object sender, EventArgs e)
        {
            try
            {
                Servico s = new Servico
                {
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Nome = txtNome.Text,
                    Descricao = txtDescricao.Text,
                    DataAgendamento = dtpAgendamento.Value,
                    Estado = "Agendado"
                };
                servicoBLL.Agendar(s);
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnConcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            servicoBLL.AlterarEstado(idSelecionado, "Realizado");
            CarregarDados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Servico s = new Servico
                {
                    IdServico = idSelecionado,
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Nome = txtNome.Text,
                    Descricao = txtDescricao.Text,
                    DataAgendamento = dtpAgendamento.Value,
                    Estado = dgvServicos.SelectedRows[0].Cells["estado"].Value.ToString()
                };
                servicoBLL.Actualizar(s);
                MessageBox.Show("Serviço actualizado!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar este serviço?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    servicoBLL.Eliminar(idSelecionado);
                    MessageBox.Show("Serviço eliminado!");
                    CarregarDados();
                    idSelecionado = 0;
                    txtNome.Clear();
                    txtDescricao.Clear();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvServicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvServicos.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_servico"].Value);
                cmbMunicipe.SelectedValue = Convert.ToInt32(row.Cells["id_municipe"].Value);
                txtNome.Text = row.Cells["nome"].Value.ToString();
                txtDescricao.Text = row.Cells["descricao"].Value.ToString();
                dtpAgendamento.Value = Convert.ToDateTime(row.Cells["data_agendamento"].Value);
            }
        }

        private void dtpAgendamento_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
