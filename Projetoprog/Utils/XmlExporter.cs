using Projetoprog.Models;
using System.Xml.Linq;

namespace Projetoprog.Utils
{
    public class XmlExporter
    {
        public string ExportarLogs(List<LogSistema> logs)
        {
            XDocument documento = new XDocument(
                new XElement("Logs",
                    logs.Select(log =>
                        new XElement("Log",
                            new XElement("Usuario", log.Usuario),
                            new XElement("Acao", log.Acao),
                            new XElement("Descricao", log.Descricao),
                            new XElement("TipoEvento", log.TipoEvento),
                            new XElement("DataHora", log.DataHora.ToString("dd/MM/yyyy HH:mm:ss"))
                        )
                    )
                )
            );

            string caminhoArquivo = Path.Combine(
                FileSystem.AppDataDirectory,
                "logs_sistema.xml"
            );

            documento.Save(caminhoArquivo);

            return caminhoArquivo;
        }
    }
}