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

    private async void EmAndamento_Tapped(object? sender, EventArgs e)
    {
        // Navega até a rota definida no AppShell para o FlyoutItem EmAndamento
        await Shell.Current.GoToAsync("//EmAndamento");
    }

    private async void Finalizados_Tapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Finalizados");
    }

    private async void Reprovados_Tapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Reprovados");
    }
}