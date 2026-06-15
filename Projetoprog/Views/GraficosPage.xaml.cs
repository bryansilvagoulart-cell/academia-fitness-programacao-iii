using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Projetoprog.Controllers;

namespace Projetoprog.Views;

public partial class GraficosPage : ContentPage
{
    public GraficosPage()
    {
        InitializeComponent();

        CarregarGrafico();
    }

    private void CarregarGrafico()
    {
        AlunoController alunoController = new AlunoController();

        var alunos = alunoController.ListarTodos();

        int ate18 = alunos.Count(a => a.Idade <= 18);
        int de19a30 = alunos.Count(a => a.Idade >= 19 && a.Idade <= 30);
        int acima30 = alunos.Count(a => a.Idade > 30);

        GraficoIdades.Series = new ISeries[]
        {
            new ColumnSeries<int>
            {
                Values = new[] { ate18, de19a30, acima30 }
            }
        };

        GraficoIdades.XAxes = new Axis[]
        {
            new Axis
            {
                Labels = new[]
                {
                    "Até 18",
                    "19 a 30",
                    "Acima de 30"
                }
            }
        };
    }
}