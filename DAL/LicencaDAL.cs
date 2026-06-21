using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class LicencaDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void Emitir(Licenca licenca)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Licenca (id_pedido, numero_licenca, tipo_licenca, data_emissao, data_validade, estado) " +
                               "VALUES (@id_ped, @num, @tipo, @d_emi, @d_val, @est)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_ped", licenca.IdPedido);
                    cmd.Parameters.AddWithValue("@num", licenca.NumeroLicenca);
                    cmd.Parameters.AddWithValue("@tipo", licenca.TipoLicenca);
                    cmd.Parameters.AddWithValue("@d_emi", licenca.DataEmissao);
                    cmd.Parameters.AddWithValue("@d_val", licenca.DataValidade);
                    cmd.Parameters.AddWithValue("@est", licenca.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarEstado(int id, string estado)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Licenca SET estado=@est WHERE id_licenca=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@est", estado);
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
                string query = "SELECT l.id_licenca, l.id_pedido, p.descricao as Pedido, l.numero_licenca, l.tipo_licenca, l.data_emissao, l.data_validade, l.estado " +
                               "FROM Licenca l JOIN Pedido p ON l.id_pedido = p.id_pedido ORDER BY l.data_emissao DESC";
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

        public void Actualizar(Licenca licenca)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Licenca SET id_pedido=@id_ped, numero_licenca=@num, tipo_licenca=@tipo, data_emissao=@d_emi, data_validade=@d_val, estado=@est WHERE id_licenca=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_ped", licenca.IdPedido);
                    cmd.Parameters.AddWithValue("@num", licenca.NumeroLicenca);
                    cmd.Parameters.AddWithValue("@tipo", licenca.TipoLicenca);
                    cmd.Parameters.AddWithValue("@d_emi", licenca.DataEmissao);
                    cmd.Parameters.AddWithValue("@d_val", licenca.DataValidade);
                    cmd.Parameters.AddWithValue("@est", licenca.Estado);
                    cmd.Parameters.AddWithValue("@id", licenca.IdLicenca);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Licenca WHERE id_licenca=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
