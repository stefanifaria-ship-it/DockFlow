namespace Dock;

public partial class Protegida : ContentPage
{
    public Protegida()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object? sender, EventArgs e)
    {
        var tipo = await SecureStorage.Default.GetAsync("tipo_usuario") ?? "";

        if (tipo == "User")
        {
            await DisplayAlertAsync("Acesso negado", "Você não tem permissão para criar processos", "OK");
            return;
        }
        await Navigation.PushAsync(new NovoProcesso());

    }
}