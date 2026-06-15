using Projetoprog.Controllers;

namespace Projetoprog.Views;

public partial class LoginPage : ContentPage
{
    private UsuarioController usuarioController = new UsuarioController();
    private Projetoprog.Services.LogService logService = new Projetoprog.Services.LogService();
    private Projetoprog.Services.ConfiguracaoService configuracaoService = new Projetoprog.Services.ConfiguracaoService();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text ?? "";
        string senha = SenhaEntry.Text ?? "";

        var usuario = usuarioController.Login(email, senha);

        if (usuario != null)
        {
            logService.RegistrarLog(
                usuario.Nome,
                "LOGIN",
                "Usuário realizou login no sistema",
                "INFO"
            );

            configuracaoService.Salvar("UltimoUsuario", usuario.Nome);
            configuracaoService.Salvar("TemaEscuro", "false");

            await DisplayAlert("Sucesso", $"Bem-vindo {usuario.Nome}", "OK");

            Application.Current.MainPage = new NavigationPage(new HomePage());
        }
        else
        {
            MensagemLabel.Text = "E-mail ou senha inválidos";
        }
    }
}