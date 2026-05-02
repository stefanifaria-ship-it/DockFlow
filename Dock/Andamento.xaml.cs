namespace Dock;

public partial class Andamento : ContentPage
{
	public Andamento()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        listaProcessos.ItemsSource = ProcessoService.ListaProcessos
            .Where(p => p.Status == "Andamento")
            .ToList();
    }
    private void Finalizar_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            processo.Status = "Finalizado";
            AtualizarLista();
        }
    }

    private void Reprovar_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            processo.Status = "Reprovado";
            AtualizarLista();
        }
    }

    void AtualizarLista()
    {
        listaProcessos.ItemsSource = null;
        listaProcessos.ItemsSource = ProcessoService.ListaProcessos
            .Where(p => p.Status == "Andamento")
            .ToList();
    }
    private async void VerDocumentos_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null && !string.IsNullOrEmpty(processo.CaminhoPDF))
        {
            await Launcher.Default.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(processo.CaminhoPDF)
            });
        }
        else
        {
            await DisplayAlertAsync("Erro", "Documento não encontrado", "OK");
        }
    }
}