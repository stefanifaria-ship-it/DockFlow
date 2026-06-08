namespace Dock;

public partial class Finalizados : ContentPage
{
	public Finalizados()
	{
		InitializeComponent();
	}

	protected async override void OnAppearing()
	{
		base.OnAppearing();

		var lista = await ProcessoService.GetProcessosAsync("Finalizado");
		listaFinalizados.ItemsSource = lista;
	}

	private async void VerDocumentos_Clicked(object? sender, EventArgs e)
	{
		var processo = (sender as Button)?.BindingContext as Processo;

		if (processo != null && !string.IsNullOrEmpty(processo.CaminhoPDF))
		{
			await Launcher.Default.OpenAsync(new OpenFileRequest { File = new ReadOnlyFile(processo.CaminhoPDF) });
		}
		else
		{
			await DisplayAlertAsync("Erro", "Documento não encontrado", "OK");
		}
	}

	private async void BtnVoltar_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//Protegida");
	}

	private async void Excluir_Clicked(object? sender, EventArgs e)
	{
		var processo = (sender as Button)?.BindingContext as Processo;

		if (processo == null)
			return;

		bool confirm = await DisplayAlert("Confirmar", "Deseja excluir esse processo permanentemente?", "Sim", "Não");

		if (!confirm)
			return;

		await ProcessoService.DeleteProcessoAsync(processo);
		var lista = await ProcessoService.GetProcessosAsync("Finalizado");
		listaFinalizados.ItemsSource = lista;
	}
}