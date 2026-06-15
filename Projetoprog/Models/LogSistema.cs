using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Projetoprog.Models
{
    public class LogSistema
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Usuario { get; set; } = string.Empty;
        public string Acao { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string TipoEvento { get; set; } = string.Empty;
        public DateTime DataHora { get; set; } = DateTime.Now;
    }
}