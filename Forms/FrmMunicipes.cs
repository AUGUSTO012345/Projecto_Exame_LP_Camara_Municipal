using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.BLL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.Forms
{
    public partial class FrmMunicipes : Form
    {
        private MunicipeBLL municipeBLL = new MunicipeBLL();
        private int idSelecionado = 0;

        public FrmMunicipes()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                dgvMunicipes.DataSource = municipeBLL.ListarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                Municipe mun = new Municipe
                {
                    Nome = txtNome.Text,
                    NIF = txtNIF.Text,
                    Morada = txtMorada.Text,
                    Telefone = txtTelefone.Text,
                    Email = txtEmail.Text
                };
                municipeBLL.Cadastrar(mun);
                MessageBox.Show("Município cadastrado com sucesso!");
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            try
            {
                Municipe mun = new Municipe
                {
                    IdMunicipe = idSelecionado,
                    Nome = txtNome.Text,
                    NIF = txtNIF.Text,
                    Morada = txtMorada.Text,
                    Telefone = txtTelefone.Text,
                    Email = txtEmail.Text
                };
                municipeBLL.Actualizar(mun);
                MessageBox.Show("Município actualizado com sucesso!");
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;
            if (MessageBox.Show("Deseja eliminar?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    municipeBLL.Eliminar(idSelecionado);
                    CarregarDados();
                    idSelecionado = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DgvMunicipes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMunicipes.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id_municipe"].Value);
                txtNome.Text = row.Cells["nome"].Value.ToString();
                txtNIF.Text = row.Cells["nif"].Value.ToString();
                txtMorada.Text = row.Cells["morada"].Value.ToString();
                txtTelefone.Text = row.Cells["telefone"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
            }
        }
    }
}
