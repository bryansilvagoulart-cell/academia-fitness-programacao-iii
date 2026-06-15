using Projetoprog.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Projetoprog.Reports
{
    public class RelatorioAlunosPdf
    {
        public string Gerar(List<Aluno> alunos)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            string caminhoArquivo = Path.Combine(
                FileSystem.AppDataDirectory,
                "relatorio_alunos.pdf"
            );

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Text("Relatório de Alunos")
                        .FontSize(24)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Data de geração: {DateTime.Now:dd/MM/yyyy HH:mm}");

                        col.Item().PaddingVertical(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Nome").Bold();
                                header.Cell().Text("Idade").Bold();
                                header.Cell().Text("Peso").Bold();
                                header.Cell().Text("Altura").Bold();
                                header.Cell().Text("Telefone").Bold();
                            });

                            foreach (var aluno in alunos)
                            {
                                table.Cell().Text(aluno.Nome);
                                table.Cell().Text(aluno.Idade.ToString());
                                table.Cell().Text(aluno.Peso.ToString());
                                table.Cell().Text(aluno.Altura.ToString());
                                table.Cell().Text(aluno.Telefone);
                            }
                        });

                        col.Item().Text($"Total de alunos: {alunos.Count}")
                            .Bold();
                    });
                });
            }).GeneratePdf(caminhoArquivo);

            return caminhoArquivo;
        }
    }
}