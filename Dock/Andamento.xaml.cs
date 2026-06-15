namespace Dock;

public partial class Andamento : ContentPage
{
	public Andamento()
	{
		InitializeComponent();
	}
    protected async override void OnAppearing()
    {
        base.OnAppearing();

        await LoadProcessos();
    }

    async System.Threading.Tasks.Task LoadProcessos()
    {
        var lista = await ProcessoService.GetProcessosAsync("Andamento");
        listaProcessos.ItemsSource = lista;
    }
    private async void Finalizar_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            processo.Status = "Finalizado";
            await ProcessoService.SaveProcessoAsync(processo);
            await AtualizarLista();
        }
    }

    private async void Reprovar_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            // Pergunta o motivo da reprovação
            string motivo = await DisplayPromptAsync("Motivo", "Informe o motivo da reprovação:", "OK", "Cancelar", "", -1, Keyboard.Text);

            if (string.IsNullOrWhiteSpace(motivo))
            {
                await DisplayAlertAsync("Aviso", "Reprovação cancelada. Motivo obrigatório.", "OK");
                return;
            }

            processo.Status = "Reprovado";
            processo.MotivoReprovacao = motivo;
            await ProcessoService.SaveProcessoAsync(processo);
            await AtualizarLista();
        }
    }

    async System.Threading.Tasks.Task AtualizarLista()
    {
        listaProcessos.ItemsSource = null;
        await LoadProcessos();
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

    private async void Detalhes_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            // Armazenar referência simples no serviço e navegar para a página de detalhes
            ProcessoService.SelectedProcesso = processo;
            await Shell.Current.GoToAsync($"processdetail");
        }
    }

    private async void Pesquisar_Clicked(object sender, EventArgs e)
    {
        // Navega para a página de pesquisa
        await Shell.Current.GoToAsync("searchpage");
    }

    private async void BtnVoltar_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Protegida");
    }
}