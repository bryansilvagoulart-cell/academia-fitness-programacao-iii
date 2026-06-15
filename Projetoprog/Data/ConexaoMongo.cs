using MongoDB.Driver;
using Projetoprog.Models;

namespace Projetoprog.Data
{
    public class ConexaoMongo
    {
        private IMongoDatabase database;

        public ConexaoMongo()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("academia_fitness_logs");
        }

        public IMongoCollection<LogSistema> Logs
        {
            get
            {
                return database.GetCollection<LogSistema>("logs");
            }
        }
    }
}