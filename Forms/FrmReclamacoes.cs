using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmReclamacoes : Form
    {
        private SGCamaraMunicipalGrupo27.BLL.ReclamacaoBLL reclamacaoBLL = new SGCamaraMunicipalGrupo27.BLL.ReclamacaoBLL();
        private SGCamaraMunicipalGrupo27.BLL.MunicipeBLL municipeBLL = new SGCamaraMunicipalGrupo27.BLL.MunicipeBLL();
        private int idSelecionado = 0;

        public FrmReclamacoes()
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
            try { dgvReclamacoes.DataSource = reclamacaoBLL.ListarTodas(); } catch { }
        }

        private void BtnRegistar_Click(object sender, EventArgs e)
        {
            try
            {
                Reclamacao r = new Reclamacao
                {
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Descricao = txtDescricao.Text,
                    Responsavel = txtResponsavel.Text,
                    Estado = "Aberta"
                };
                reclamacaoBLL.Registar(r);
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnResolver_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            reclamacaoBLL.AlterarEstado(idSelecionado, "Resolvida", txtResponsavel.Text);
            CarregarDados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Reclamacao r = new Reclamacao
                {
                    Id = idSelecionado,
                    IdMunicipe = Convert.ToInt32(cmbMunicipe.SelectedValue),
                    Descricao = txtDescricao.Text,
                    Responsavel = txtResponsavel.Text,
                    Estado = dgvReclamacoes.SelectedRows[0].Cells["estado"].Value.ToString()
                };
                reclamacaoBLL.Actualizar(r);
                MessageBox.Show("Reclamação actualizada!");
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar esta reclamação?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    reclamacaoBLL.Eliminar(idSelecionado);
                    MessageBox.Show("Reclamação eliminada!");
                    CarregarDados();
                    idSelecionado = 0;
                    txtDescricao.Clear();
                    txtResponsavel.Clear();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void DgvReclamacoes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReclamacoes.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_reclamacao"].Value);
                cmbMunicipe.SelectedValue = Convert.ToInt32(row.Cells["id_municipe"].Value);
                txtDescricao.Text = row.Cells["descricao"].Value.ToString();
                txtResponsavel.Text = row.Cells["responsavel"].Value?.ToString();
            }
        }
    }
}
