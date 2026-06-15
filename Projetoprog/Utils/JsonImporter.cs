using Newtonsoft.Json;
using Projetoprog.Models;

namespace Projetoprog.Utils
{
    public class JsonImporter
    {
        public List<Aluno> ImportarAlunos(string caminhoArquivo)
        {
            string json = File.ReadAllText(caminhoArquivo);

            List<Aluno>? alunos = JsonConvert.DeserializeObject<List<Aluno>>(json);

            return alunos ?? new List<Aluno>();
        }
    }
}