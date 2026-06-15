using MySql.Data.MySqlClient;
using Projetoprog.Data;
using Projetoprog.Interfaces;
using Projetoprog.Models;

namespace Projetoprog.DAO
{
    public class UsuarioDAO : IDAO
    {
        private ConexaoMySql conexao = new ConexaoMySql();

        public Usuario? BuscarPorEmailESenha(string email, string senha)
        {
            using MySqlConnection conn = conexao.Conectar();

            conn.Open();

            string sql = @"SELECT id, nome, email, senha, tipo 
                           FROM usuarios 
                           WHERE email = @Email AND senha = @Senha";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Senha", senha);

            using MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Usuario
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Email = reader.GetString("email"),
                    Senha = reader.GetString("senha"),
                    Tipo = reader.GetString("tipo")
                };
            }



            return null;
        }

        public bool Salvar() { return false; }
        public bool Atualizar() { return false; }
        public bool Excluir(int id) { return false; }
    }
}
