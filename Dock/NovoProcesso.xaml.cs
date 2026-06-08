namespace Dock;

public partial class NovoProcesso : ContentPage
{
    string caminhoPDF = "";

    public NovoProcesso()
    {
        InitializeComponent();
    }

    private async void BtnSalvar_Clicked(object? sender, EventArgs e)
    {
        string cliente = txtCliente.Text ?? "";
        string processo = txtProcesso.Text ?? "";

        if (string.IsNullOrWhiteSpace(cliente) || string.IsNullOrWhiteSpace(processo))
        {
            await DisplayAlertAsync("Erro", "Preencha os campos obrigatórios", "OK");
            return;
        }

        if (string.IsNullOrEmpty(caminhoPDF))
        {
            await DisplayAlertAsync("Erro", "Adicione o PDF dos documentos", "OK");
            return;
        }

        var novo = new Processo
        {
            Cliente = cliente,
            NomeProcesso = processo,
            Status = "Andamento",
            CaminhoPDF = caminhoPDF,
            Email = txtEmail.Text ?? "",
            Telefone = txtTelefone.Text ?? ""
        };

        await ProcessoService.SaveProcessoAsync(novo);

        await DisplayAlertAsync("Sucesso", "Processo criado!", "OK");
        await Navigation.PopAsync();
    }


    private async void BtnSelecionarPDF_Clicked(object? sender, EventArgs e)
    {
        try
        {
            var resultado = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selecione o PDF",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.Android, new[] { "application/pdf" } },
                    { DevicePlatform.WinUI, new[] { ".pdf" } }
                })
            });

            if (resultado != null)
            {
                lblPDF.Text = resultado.FileName;
                caminhoPDF = resultado.FullPath;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }
}