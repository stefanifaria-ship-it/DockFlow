namespace Dock;

public partial class ProcessDetailPage : ContentPage
{
	public ProcessDetailPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Carrega o processo selecionado previamente no serviço
		if (ProcessoService.SelectedProcesso != null)
		{
			BindingContext = ProcessoService.SelectedProcesso;
		}
		else
		{
			// Se não houver processo selecionado, volta para a página anterior
			_ = Shell.Current.GoToAsync("..");
		}
	}

	private async void AbrirPDF_Clicked(object? sender, EventArgs e)
	{
		var processo = BindingContext as Processo;

		if (processo != null && !string.IsNullOrEmpty(processo.CaminhoPDF))
		{
			try
			{
				await Launcher.Default.OpenAsync(new OpenFileRequest
				{
					File = new ReadOnlyFile(processo.CaminhoPDF)
				});
			}
			catch (Exception ex)
			{
				await DisplayAlertAsync("Erro", ex.Message, "OK");
			}
		}
		else
		{
			await DisplayAlertAsync("Erro", "Documento não encontrado", "OK");
		}
	}

	private async void Voltar_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}