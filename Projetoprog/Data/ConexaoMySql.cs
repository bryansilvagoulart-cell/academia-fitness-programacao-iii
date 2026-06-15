using MySql.Data.MySqlClient;

namespace Projetoprog.Data
{
    public class ConexaoMySql
    {
        private string connectionString = "server=localhost;database=academia_fitness;user=root;password=SUA_SENHA;";

        public MySqlConnection Conectar()
        {
            return new MySqlConnection(connectionString);
        }
    }
}