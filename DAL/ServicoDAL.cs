using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class ServicoDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void Agendar(Servico servico)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Servico (id_municipe, nome, descricao, data_agendamento, estado) " +
                               "VALUES (@id_mun, @nome, @desc, @d_ag, @est)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", servico.IdMunicipe);
                    cmd.Parameters.AddWithValue("@nome", servico.Nome);
                    cmd.Parameters.AddWithValue("@desc", servico.Descricao);
                    cmd.Parameters.AddWithValue("@d_ag", servico.DataAgendamento);
                    cmd.Parameters.AddWithValue("@est", servico.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarEstado(int id, string estado)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Servico SET estado=@est WHERE id_servico=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@est", estado);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT s.id_servico, s.id_municipe, m.nome as Municipe, s.nome, s.descricao, s.data_agendamento, s.estado " +
                               "FROM Servico s JOIN Municipe m ON s.id_municipe = m.id_municipe ORDER BY s.data_agendamento";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public void Actualizar(Servico servico)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Servico SET id_municipe=@id_mun, nome=@nome, descricao=@desc, data_agendamento=@d_ag, estado=@est WHERE id_servico=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", servico.IdMunicipe);
                    cmd.Parameters.AddWithValue("@nome", servico.Nome);
                    cmd.Parameters.AddWithValue("@desc", servico.Descricao);
                    cmd.Parameters.AddWithValue("@d_ag", servico.DataAgendamento);
                    cmd.Parameters.AddWithValue("@est", servico.Estado);
                    cmd.Parameters.AddWithValue("@id", servico.IdServico);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Servico WHERE id_servico=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
