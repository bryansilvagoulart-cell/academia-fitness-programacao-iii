using SQLite;
using Projetoprog.Models;

namespace Projetoprog.Data
{
    public class ConexaoSQLite
    {
        private SQLiteConnection conexao;

        public ConexaoSQLite()
        {
            string caminhoBanco = Path.Combine(
                FileSystem.AppDataDirectory,
                "configuracoes.db"
            );

            conexao = new SQLiteConnection(caminhoBanco);

            conexao.CreateTable<ConfiguracaoLocal>();
        }

        public SQLiteConnection Conexao
        {
            get { return conexao; }
        }
    }
}