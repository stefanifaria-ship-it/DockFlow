namespace Dock;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        VerificarUsuario();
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
}