using MongoDB.Driver;
using Projetoprog.Data;
using Projetoprog.Interfaces;
using Projetoprog.Models;

namespace Projetoprog.DAO
{
    public class LogDAO : IDAO
    {
        private ConexaoMongo conexao = new ConexaoMongo();

        public void Registrar(LogSistema log)
        {
            conexao.Logs.InsertOne(log);
        }

        public List<LogSistema> ListarTodos()
        {
            return conexao.Logs.Find(_ => true).ToList();
        }

        public bool Salvar() { return false; }
        public bool Atualizar() { return false; }
        public bool Excluir(int id) { return false; }
    }
}