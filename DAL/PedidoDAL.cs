using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;
using SGCamaraMunicipalGrupo27.Exceptions;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class PedidoDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void Submeter(Pedido pedido)
        {
            if (ExistePedidoPendente(pedido.IdMunicipe, pedido.Descricao))
            {
                throw new PedidoJaSubmetidoException();
            }

            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Pedido (id_municipio, descricao, estado) VALUES (@id_mun, @desc, @est)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", pedido.IdMunicipe);
                    cmd.Parameters.AddWithValue("@desc", pedido.Descricao);
                    cmd.Parameters.AddWithValue("@est", pedido.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarEstado(int idPedido, string novoEstado)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Pedido SET estado=@est WHERE id_pedido=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@est", novoEstado);
                    cmd.Parameters.AddWithValue("@id", idPedido);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ListarTodos()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT p.id_pedido, m.nome as Municipio, p.descricao, p.data_pedido, p.estado " +
                               "FROM Pedido p JOIN Municipio m ON p.id_municipio = m.id_municipio ORDER BY p.data_pedido DESC";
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

        private bool ExistePedidoPendente(int idMunicipe, string descricao)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT COUNT(*) FROM Pedido WHERE id_municipio=@id_mun AND descricao=@desc AND estado='Submetido'";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", idMunicipe);
                    cmd.Parameters.AddWithValue("@desc", descricao);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void Actualizar(Pedido pedido)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Pedido SET id_municipio=@id_mun, descricao=@desc, estado=@est WHERE id_pedido=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_mun", pedido.IdMunicipe);
                    cmd.Parameters.AddWithValue("@desc", pedido.Descricao);
                    cmd.Parameters.AddWithValue("@est", pedido.Estado);
                    cmd.Parameters.AddWithValue("@id", pedido.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Pedido WHERE id_pedido=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
