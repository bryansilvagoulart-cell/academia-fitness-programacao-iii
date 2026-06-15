namespace Projetoprog.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public decimal Peso { get; set; }
        public decimal Altura { get; set; }
        public string Telefone { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;
    }
}