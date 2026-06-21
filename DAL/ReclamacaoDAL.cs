using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class ReclamacaoDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void Registar(Reclamacao reclamacao)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Reclamacao (id_municipe, descricao, responsavel, estado) VALUES (@id_mun, @desc, @resp, @est)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", reclamacao.IdMunicipe);
                    cmd.Parameters.AddWithValue("@desc", reclamacao.Descricao);
                    cmd.Parameters.AddWithValue("@resp", reclamacao.Responsavel ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@est", reclamacao.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarEstado(int id, string estado, string responsavel = null)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Reclamacao SET estado=@est";
                if (responsavel != null) query += ", responsavel=@resp";
                query += " WHERE id_reclamacao=@id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@est", estado);
                    if (responsavel != null) cmd.Parameters.AddWithValue("@resp", responsavel);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ListarTodas()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT r.id_reclamacao, r.id_municipe, m.nome as Municipe, r.descricao, r.data_reclamacao, r.responsavel, r.estado " +
                               "FROM Reclamacao r JOIN Municipe m ON r.id_municipe = m.id_municipe ORDER BY r.data_reclamacao DESC";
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

        public void Actualizar(Reclamacao reclamacao)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Reclamacao SET id_municipe=@id_mun, descricao=@desc, responsavel=@resp, estado=@est WHERE id_reclamacao=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", reclamacao.IdMunicipe);
                    cmd.Parameters.AddWithValue("@desc", reclamacao.Descricao);
                    cmd.Parameters.AddWithValue("@resp", string.IsNullOrEmpty(reclamacao.Responsavel) ? (object)DBNull.Value : reclamacao.Responsavel);
                    cmd.Parameters.AddWithValue("@est", reclamacao.Estado);
                    cmd.Parameters.AddWithValue("@id", reclamacao.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Reclamacao WHERE id_reclamacao=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
