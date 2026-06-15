using SQLite;

namespace Projetoprog.Models
{
    public class ConfiguracaoLocal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Chave { get; set; } = string.Empty;

        public string Valor { get; set; } = string.Empty;
    }
}