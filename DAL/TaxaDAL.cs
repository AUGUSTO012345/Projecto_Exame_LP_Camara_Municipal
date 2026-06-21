using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class TaxaDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void GerarGuia(Taxa taxa)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Taxa (id_pedido, valor, estado_pagamento) VALUES (@id_ped, @val, @est)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_ped", taxa.IdPedido);
                    cmd.Parameters.AddWithValue("@val", taxa.Valor);
                    cmd.Parameters.AddWithValue("@est", taxa.EstadoPagamento);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void RegistarPagamento(int id, DateTime dataPagamento)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Taxa SET estado_pagamento='Pago', data_pagamento=@dp WHERE id_taxa=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@dp", dataPagamento);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ConsultarDivida()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT t.id_taxa, t.id_pedido, p.descricao as Pedido, t.valor, t.data_pagamento, t.estado_pagamento " +
                               "FROM Taxa t JOIN Pedido p ON t.id_pedido = p.id_pedido WHERE t.estado_pagamento = 'Pendente'";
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

        public DataTable ListarTodas()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT t.id_taxa, t.id_pedido, p.descricao as Pedido, t.valor, t.data_pagamento, t.estado_pagamento " +
                               "FROM Taxa t JOIN Pedido p ON t.id_pedido = p.id_pedido";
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

        public void Actualizar(Taxa taxa)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Taxa SET id_pedido=@id_ped, valor=@val, data_pagamento=@dp, estado_pagamento=@est WHERE id_taxa=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_ped", taxa.IdPedido);
                    cmd.Parameters.AddWithValue("@val", taxa.Valor);
                    cmd.Parameters.AddWithValue("@dp", taxa.DataPagamento.HasValue ? (object)taxa.DataPagamento.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@est", taxa.EstadoPagamento);
                    cmd.Parameters.AddWithValue("@id", taxa.IdTaxa);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Taxa WHERE id_taxa=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
