using Newtonsoft.Json;
using Projetoprog.Models;

namespace Projetoprog.Utils
{
    public class JsonExporter
    {
        public string ExportarAlunos(List<Aluno> alunos)
        {
            string json = JsonConvert.SerializeObject(
                alunos,
                Formatting.Indented
            );

            string caminhoArquivo = Path.Combine(
                FileSystem.AppDataDirectory,
                "alunos.json"
            );

            File.WriteAllText(caminhoArquivo, json);

            return caminhoArquivo;
        }
    }
}