namespace Dock;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object? sender, EventArgs e)
    {
        try
        {
            List<DadosUsuarios> lista_usuarios = new List<DadosUsuarios>()
            {
                new DadosUsuarios() { Usuario = "admin", Senha = "admin", Tipo = "Admin" },
                new DadosUsuarios() { Usuario = "user", Senha = "user", Tipo = "User" },

            };

            DadosUsuarios dados_digitados = new DadosUsuarios()

            {
                Usuario = txt_usuario.Text ?? "",
                Senha = txt_senha.Text ?? ""
            };

            var usuario_encontrado = lista_usuarios.FirstOrDefault(i =>
            dados_digitados.Usuario == i.Usuario &&
            dados_digitados.Senha == i.Senha);

            if (usuario_encontrado != null)
            {
                await SecureStorage.Default.SetAsync("usuario_logado", usuario_encontrado.Usuario);
                await SecureStorage.Default.SetAsync("tipo_usuario", usuario_encontrado.Tipo);

                Application.Current?.Windows[0].Page = new AppShell();
            }
            else
            {
                throw new Exception("Usuario ou senha incorretos");
            }

        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "Fechar");
        }
    }
}