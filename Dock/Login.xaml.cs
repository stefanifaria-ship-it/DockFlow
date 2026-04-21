namespace Dock;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            List<DadosUsuarios> lista_usuarios = new List<DadosUsuarios>()
            {
                new DadosUsuarios() { Usuario = "admin", Senha = "admin" },
                new DadosUsuarios() { Usuario = "user", Senha = "user" }
            };

            DadosUsuarios dados_digitados = new DadosUsuarios()

            {
                Usuario = txt_usuario.Text,
                Senha = txt_senha.Text
            };

            if (lista_usuarios.Any(i => dados_digitados.Usuario == i.Usuario &&
                                       dados_digitados.Senha == i.Senha))
            {

                await SecureStorage.Default.SetAsync("usuario_logado", dados_digitados.Usuario);

                App.Current.MainPage = new AppShell();
            }
            else
            {
                throw new Exception("Usuario ou senha incorretos");
            }



        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Fechar");
        }
    }
}