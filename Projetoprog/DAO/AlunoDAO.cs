using MySql.Data.MySqlClient;
using Projetoprog.Data;
using Projetoprog.Models;

namespace Projetoprog.DAO
{
    public class AlunoDAO
    {
        private ConexaoMySql conexao = new ConexaoMySql();

        public bool Salvar(Aluno aluno)
        {
            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = @"INSERT INTO alunos 
                           (nome, idade, peso, altura, telefone, foto)
                           VALUES 
                           (@Nome, @Idade, @Peso, @Altura, @Telefone, @Foto)";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
            cmd.Parameters.AddWithValue("@Idade", aluno.Idade);
            cmd.Parameters.AddWithValue("@Peso", aluno.Peso);
            cmd.Parameters.AddWithValue("@Altura", aluno.Altura);
            cmd.Parameters.AddWithValue("@Telefone", aluno.Telefone);
            cmd.Parameters.AddWithValue("@Foto", aluno.Foto);

            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Aluno> ListarTodos()
        {
            List<Aluno> alunos = new List<Aluno>();

            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = "SELECT id, nome, idade, peso, altura, telefone, foto FROM alunos ORDER BY nome";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Aluno aluno = new Aluno
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Idade = reader.GetInt32("idade"),
                    Peso = reader.GetDecimal("peso"),
                    Altura = reader.GetDecimal("altura"),
                    Telefone = reader.GetString("telefone"),
                    Foto = reader.GetString("foto")
                };

                alunos.Add(aluno);
            }

            return alunos;
        }

        public List<Aluno> PesquisarPorNome(string nome)
        {
            List<Aluno> alunos = new List<Aluno>();

            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = @"SELECT id, nome, idade, peso, altura, telefone, foto 
                   FROM alunos 
                   WHERE nome LIKE @Nome 
                   ORDER BY nome";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nome", "%" + nome + "%");

            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Aluno aluno = new Aluno
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Idade = reader.GetInt32("idade"),
                    Peso = reader.GetDecimal("peso"),
                    Altura = reader.GetDecimal("altura"),
                    Telefone = reader.GetString("telefone"),
                    Foto = reader.GetString("foto")
                };

                alunos.Add(aluno);
            }

            return alunos;
        }

        public bool Excluir(int id)
        {
            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = "DELETE FROM alunos WHERE id = @Id";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Aluno? BuscarPorId(int id)
        {
            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = "SELECT id, nome, idade, peso, altura, telefone, foto FROM alunos WHERE id = @Id";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Aluno
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Idade = reader.GetInt32("idade"),
                    Peso = reader.GetDecimal("peso"),
                    Altura = reader.GetDecimal("altura"),
                    Telefone = reader.GetString("telefone"),
                    Foto = reader.GetString("foto")
                };
            }

            return null;
        }


        public bool Atualizar(Aluno aluno)
        {
            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = @"UPDATE alunos 
                   SET nome = @Nome,
                       idade = @Idade,
                       peso = @Peso,
                       altura = @Altura,
                       telefone = @Telefone
                   WHERE id = @Id";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
            cmd.Parameters.AddWithValue("@Idade", aluno.Idade);
            cmd.Parameters.AddWithValue("@Peso", aluno.Peso);
            cmd.Parameters.AddWithValue("@Altura", aluno.Altura);
            cmd.Parameters.AddWithValue("@Telefone", aluno.Telefone);
            cmd.Parameters.AddWithValue("@Id", aluno.Id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ExisteAluno(string nome, string telefone)
        {
            using MySqlConnection conn = conexao.Conectar();
            conn.Open();

            string sql = @"SELECT COUNT(*) 
                   FROM alunos 
                   WHERE nome = @Nome AND telefone = @Telefone";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", nome);
            cmd.Parameters.AddWithValue("@Telefone", telefone);

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            return total > 0;
        }

    }
}