namespace Dock;

public partial class Reprovados : ContentPage
{
	public Reprovados()
	{
		InitializeComponent();
	}

	protected async override void OnAppearing()
	{
		base.OnAppearing();

		var lista = await ProcessoService.GetProcessosAsync("Reprovado");
		listaReprovados.ItemsSource = lista;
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

	private async void Excluir_Clicked(object? sender, EventArgs e)
	{
		var processo = (sender as Button)?.BindingContext as Processo;

		if (processo == null)
			return;

		bool confirm = await DisplayAlert("Confirmar", "Deseja excluir esse processo permanentemente?", "Sim", "Não");

		if (!confirm)
			return;

		await ProcessoService.DeleteProcessoAsync(processo);
		var lista = await ProcessoService.GetProcessosAsync("Reprovado");
		listaReprovados.ItemsSource = lista;
	}

	private async void BtnVoltar_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//Protegida");
	}

	private async void Pesquisar_Clicked(object sender, EventArgs e)
	{
		// Navega para a página de pesquisa (SearchPage)
		await Shell.Current.GoToAsync("searchpage");
	}

	private async void VerMotivo_Clicked(object? sender, EventArgs e)
	{
		var processo = (sender as Button)?.BindingContext as Processo;

		if (processo == null)
			return;

		string motivo = processo.MotivoReprovacao ?? "Sem motivo informado";
		await DisplayAlert("Motivo da reprovação", motivo, "OK");
	}
}
