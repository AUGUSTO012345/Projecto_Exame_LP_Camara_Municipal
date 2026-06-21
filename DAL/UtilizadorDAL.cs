using System;
using System.Data;
using MySql.Data.MySqlClient;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class UtilizadorDAL
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        public Utilizador Autenticar(string username, string password)
        {
            Utilizador utilizador = null;
            using (MySqlConnection conn = conexaoBD.AbrirConexao())
            {
                string query = "SELECT * FROM Utilizador WHERE username = @user AND password_hash = @pass";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            utilizador = new Utilizador
                            {
                                IdUtilizador = Convert.ToInt32(reader["id_utilizador"]),
                                Username = reader["username"].ToString(),
                                PasswordHash = reader["password_hash"].ToString(),
                                NomeCompleto = reader["nome_completo"].ToString(),
                                Role = reader["role"].ToString(),
                                DataCriacao = Convert.ToDateTime(reader["data_criacao"])
                            };
                        }
                    }
                }
            }
            return utilizador;
        }
    }
}
