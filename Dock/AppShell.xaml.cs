namespace Dock;

public partial class AppShell : Shell
{

    public AppShell()
    {
        InitializeComponent();
        VerificarUsuario();
        // Registra a rota para a página de detalhes do processo
        Routing.RegisterRoute("processdetail", typeof(ProcessDetailPage));
        // Registra rota para SearchPage para navegação por rota
        Routing.RegisterRoute("searchpage", typeof(SearchPage));


    }

    private async void VerificarUsuario()
    {
        var usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");

        if (string.IsNullOrEmpty(usuario_logado))
        {
            Application.Current?.Windows[0].Page = new Login();
        }
    }

    private async void MenuItem_Clicked(object? sender, EventArgs e)
    {
        bool confirmacao = await DisplayAlertAsync("Desconectar", "Sair do App?", "Sim", "Não");

        if (confirmacao)
        {
            SecureStorage.Default.Remove("usuario_logado");
            SecureStorage.Default.Remove("tipo_usuario");

            Application.Current?.Windows[0].Page = new Login();
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {

    }

    private async void OpenAndamento_Clicked(object sender, EventArgs e)
    {
        // Navega até a rota do FlyoutItem EmAndamento
        await Shell.Current.GoToAsync("//EmAndamento");
    }

    private async void PesquisarMenuItem_Clicked(object sender, EventArgs e)
    {
        // Abre a página de pesquisa diretamente (instância em código)
        await Shell.Current.Navigation.PushAsync(new SearchPage());
    }
}