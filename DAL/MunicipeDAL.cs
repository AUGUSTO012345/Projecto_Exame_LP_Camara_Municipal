using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class MunicipeDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public void Cadastrar(Municipe municipe)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "INSERT INTO Municipe (nome, nif, morada, telefone, email) VALUES (@nome, @nif, @morada, @telefone, @email)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", municipe.Nome);
                    cmd.Parameters.AddWithValue("@nif", municipe.NIF);
                    cmd.Parameters.AddWithValue("@morada", municipe.Morada);
                    cmd.Parameters.AddWithValue("@telefone", municipe.Telefone);
                    cmd.Parameters.AddWithValue("@email", municipe.Email);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Actualizar(Municipe municipe)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "UPDATE Municipe SET nome=@nome, nif=@nif, morada=@morada, telefone=@telefone, email=@email WHERE id_municipe=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", municipe.Nome);
                    cmd.Parameters.AddWithValue("@nif", municipe.NIF);
                    cmd.Parameters.AddWithValue("@morada", municipe.Morada);
                    cmd.Parameters.AddWithValue("@telefone", municipe.Telefone);
                    cmd.Parameters.AddWithValue("@email", municipe.Email);
                    cmd.Parameters.AddWithValue("@id", municipe.IdMunicipe);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "DELETE FROM Municipe WHERE id_municipe=@id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable Pesquisar(string termoBusca)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT * FROM Municipe WHERE nome LIKE @busca OR nif LIKE @busca";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@busca", "%" + termoBusca + "%");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable ListarTodos()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT * FROM Municipe";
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
    }
}
