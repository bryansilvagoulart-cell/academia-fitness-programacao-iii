using Projetoprog.Controllers;
using Projetoprog.Utils;
using Projetoprog.Reports;

namespace Projetoprog.Views;

public partial class HomePage : ContentPage
{
    private Projetoprog.Services.ConfiguracaoService configuracaoService = new Projetoprog.Services.ConfiguracaoService();

    public HomePage()
    {
        InitializeComponent();

        string ultimoUsuario = configuracaoService.Buscar("UltimoUsuario");
        UltimoUsuarioLabel.Text = $"Último usuário: {ultimoUsuario}";
        AlunoController alunoController = new AlunoController();
        TotalAlunosLabel.Text = alunoController.ListarTodos().Count.ToString();
    }

    private async void OnAlunosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AlunosPage());
    }

    private async void OnExportarLogsClicked(object sender, EventArgs e)
    {
        LogController logController = new LogController();
        XmlExporter exporter = new XmlExporter();

        var logs = logController.ListarTodos();

        string caminho = exporter.ExportarLogs(logs);

        await DisplayAlert(
            "Sucesso",
            $"Logs exportados em XML:\n{caminho}",
            "OK"
        );
    }
    private async void OnExportarAlunosJsonClicked(object sender, EventArgs e)
    {
        AlunoController alunoController = new AlunoController();
        JsonExporter exporter = new JsonExporter();

        var alunos = alunoController.ListarTodos();

        string caminho = exporter.ExportarAlunos(alunos);

        await DisplayAlert(
            "Sucesso",
            $"Alunos exportados em JSON:\n{caminho}",
            "OK"
        );
    }

    private async void OnGerarPdfClicked(object sender, EventArgs e)
    {
        AlunoController alunoController = new AlunoController();
        RelatorioAlunosPdf relatorio = new RelatorioAlunosPdf();

        var alunos = alunoController.ListarTodos();

        string caminho = relatorio.Gerar(alunos);

        await DisplayAlert(
            "Sucesso",
            $"PDF gerado:\n{caminho}",
            "OK"
        );
    }

    private async void OnGraficosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GraficosPage());
    }

    private async void OnImportarAlunosJsonClicked(object sender, EventArgs e)
    {
        var arquivo = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Selecione o arquivo JSON de alunos"
        });

        if (arquivo == null)
        {
            return;
        }

        JsonImporter importer = new JsonImporter();
        AlunoController alunoController = new AlunoController();

        var alunos = importer.ImportarAlunos(arquivo.FullPath);

        int total = alunoController.ImportarAlunos(alunos);

        await DisplayAlert(
            "Sucesso",
            $"{total} alunos importados com sucesso!",
            "OK"
        );
        TotalAlunosLabel.Text = alunoController.ListarTodos().Count.ToString();
    }
    private async void OnSairClicked(object sender, EventArgs e)
    {
        Projetoprog.Services.LogService logService = new Projetoprog.Services.LogService();

        logService.RegistrarLog(
            "Administrador",
            "LOGOUT",
            "Usuário saiu do sistema",
            "INFO"
        );

        await DisplayAlert("Logout", "Você saiu do sistema.", "OK");

        Application.Current.MainPage = new LoginPage();
    }
}