using Projetoprog.Controllers;
using Projetoprog.Models;

namespace Projetoprog.Views;

public partial class AlunosPage : ContentPage
{
    private AlunoController alunoController = new AlunoController();
    private Projetoprog.Services.LogService logService = new Projetoprog.Services.LogService();
    private int alunoEditandoId = 0;
    private string caminhoFoto = "";

    public AlunosPage()
    {
        InitializeComponent();

        CarregarAlunos();
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NomeEntry.Text))
        {
            await DisplayAlert("Erro", "Informe o nome do aluno.", "OK");
            return;
        }

        if (!int.TryParse(IdadeEntry.Text, out int idade))
        {
            await DisplayAlert("Erro", "Idade inválida.", "OK");
            return;
        }

        if (!decimal.TryParse(PesoEntry.Text, out decimal peso))
        {
            await DisplayAlert("Erro", "Peso inválido.", "OK");
            return;
        }

        if (!decimal.TryParse(AlturaEntry.Text, out decimal altura))
        {
            await DisplayAlert("Erro", "Altura inválida.", "OK");
            return;
        }

        Aluno aluno = new Aluno
        {
            Nome = NomeEntry.Text ?? "",
            Idade = idade,
            Peso = peso,
            Altura = altura,
            Telefone = TelefoneEntry.Text ?? "",
            Foto = caminhoFoto
        };

        bool salvou;

        if (alunoEditandoId > 0)
        {
            aluno.Id = alunoEditandoId;
            salvou = alunoController.AtualizarAluno(aluno);

            if (salvou)
            {
                logService.RegistrarLog(
                    "Administrador",
                    "ATUALIZACAO",
                    $"Aluno {aluno.Nome} atualizado",
                    "INFO"
                );
            }
        }
        else
        {
            salvou = alunoController.SalvarAluno(aluno);

            if (salvou)
            {
                logService.RegistrarLog(
                    "Administrador",
                    "CADASTRO",
                    $"Aluno {aluno.Nome} cadastrado",
                    "INFO"
                );
            }
        }


        if (salvou)
        {
            await DisplayAlert("Sucesso", "Aluno cadastrado com sucesso!", "OK");

            NomeEntry.Text = "";
            IdadeEntry.Text = "";
            PesoEntry.Text = "";
            AlturaEntry.Text = "";
            TelefoneEntry.Text = "";
            caminhoFoto = "";
            FotoAluno.Source = null;
            alunoEditandoId = 0;
            CarregarAlunos();
        }
        else
        {
            await DisplayAlert("Erro", "Não foi possível salvar o aluno.", "OK");
        }
    }

    private void CarregarAlunos()
    {
        AlunosCollection.ItemsSource = alunoController.ListarTodos();
    }

    private void OnPesquisarClicked(object sender, EventArgs e)
    {
        string nome = PesquisaEntry.Text ?? "";

        AlunosCollection.ItemsSource = alunoController.PesquisarPorNome(nome);
    }

    private async void OnExcluirClicked(object sender, EventArgs e)
    {
        Button botao = (Button)sender;
        int id = Convert.ToInt32(botao.CommandParameter);

        bool confirmar = await DisplayAlert(
            "Confirmar",
            "Deseja realmente excluir este aluno?",
            "Sim",
            "Não"
        );

        if (confirmar)
        {
            bool excluiu = alunoController.ExcluirAluno(id);

            if (excluiu)
            {
                logService.RegistrarLog(
                    "Administrador",
                    "EXCLUSAO",
                    $"Aluno ID {id} excluído",
                    "WARNING"
                );
            }

            if (excluiu)
            {
                await DisplayAlert("Sucesso", "Aluno excluído com sucesso!", "OK");
                CarregarAlunos();
            }
            else
            {
                await DisplayAlert("Erro", "Não foi possível excluir o aluno.", "OK");
            }
        }
    }

    private void OnEditarClicked(object sender, EventArgs e)
    {
        Button botao = (Button)sender;
        int id = Convert.ToInt32(botao.CommandParameter);

        Aluno? aluno = alunoController.BuscarPorId(id);

        if (aluno != null)
        {
            alunoEditandoId = aluno.Id;

            NomeEntry.Text = aluno.Nome;
            IdadeEntry.Text = aluno.Idade.ToString();
            PesoEntry.Text = aluno.Peso.ToString();
            AlturaEntry.Text = aluno.Altura.ToString();
            TelefoneEntry.Text = aluno.Telefone;
        }
    }

    private async void OnSelecionarFotoClicked(object sender, EventArgs e)
    {
        var arquivo = await FilePicker.Default.PickAsync(
            new PickOptions
            {
                PickerTitle = "Selecione uma foto"
            });

        if (arquivo != null)
        {
            caminhoFoto = arquivo.FullPath;

            FotoAluno.Source = ImageSource.FromFile(caminhoFoto);
        }
    }
}