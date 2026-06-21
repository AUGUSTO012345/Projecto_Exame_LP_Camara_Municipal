using MySql.Data.MySqlClient;

namespace SGCamaraMunicipalGrupo27.DAL
{
    public class ConexaoBD
    {
        private readonly string connectionString = "Server=localhost;Database=gestao_camara;Uid=root;Pwd=;";

        public MySqlConnection AbrirConexao()
        {
            MySqlConnection conexao = new MySqlConnection(connectionString);
            conexao.Open();
            return conexao;
        }
    }
}
