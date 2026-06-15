using System;
using System.Linq;

namespace Dock;

public class SearchPage : ContentPage
{
    Entry txtPesquisa;
    CollectionView resultadosList;

    public SearchPage()
    {
        Title = "Pesquisar";
        BackgroundColor = Colors.White;

        txtPesquisa = new Entry { Placeholder = "Nome do processo", HorizontalOptions = LayoutOptions.FillAndExpand };
        var btnPesquisar = new Button { Text = "Pesquisar", BackgroundColor = Color.FromArgb("#007ACC"), TextColor = Colors.White };
        btnPesquisar.Clicked += BtnPesquisar_Clicked;

        resultadosList = new CollectionView { VerticalOptions = LayoutOptions.FillAndExpand };
        resultadosList.ItemTemplate = new DataTemplate(() =>
        {
            var border = new Border { Stroke = Colors.Black, Padding = 10, Margin = 5 };

            var cliente = new Label { FontAttributes = FontAttributes.Bold };
            cliente.SetBinding(Label.TextProperty, "Cliente");
            var nome = new Label();
            nome.SetBinding(Label.TextProperty, "NomeProcesso");
            var status = new Label { FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.EndAndExpand };
            status.SetBinding(Label.TextProperty, "Status");
            var email = new Label();
            email.SetBinding(Label.TextProperty, "Email");

            var detalhesBtn = new Button { Text = "Detalhes", BackgroundColor = Color.FromArgb("#007ACC"), TextColor = Colors.White };
            detalhesBtn.Clicked += Detalhes_Clicked;
            var verPdfBtn = new Button { Text = "Ver PDF", BackgroundColor = Color.FromArgb("#001B7A"), TextColor = Colors.White };
            verPdfBtn.Clicked += VerDocumentos_Clicked;

            var hButtons = new HorizontalStackLayout { Spacing = 10 };
            hButtons.Add(detalhesBtn);
            hButtons.Add(verPdfBtn);

            // Right aligned colored block with status text inside
            var statusBlock = new Frame
            {
                WidthRequest = 110,
                HeightRequest = 40,
                CornerRadius = 8,
                HasShadow = true,
                Padding = 6,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                BorderColor = Colors.Black
            };
            statusBlock.SetBinding(VisualElement.BackgroundColorProperty, new Binding("Status", converter: new StatusToColorConverter()));
            var statusLabel = new Label
            {
                TextColor = Colors.White,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                VerticalOptions = LayoutOptions.Center
            };
            statusLabel.SetBinding(Label.TextProperty, "Status");
            statusBlock.Content = statusLabel;

            var leftColumn = new VerticalStackLayout { HorizontalOptions = LayoutOptions.FillAndExpand };
            leftColumn.Add(cliente);
            leftColumn.Add(nome);
            leftColumn.Add(email);
            leftColumn.Add(hButtons);

            var mainRow = new HorizontalStackLayout { Spacing = 10 };
            mainRow.Add(leftColumn);
            mainRow.Add(statusBlock);

            border.Content = mainRow;

            return border;
        });

        var top = new HorizontalStackLayout { Spacing = 10 };
        top.Add(txtPesquisa);
        top.Add(btnPesquisar);

        var voltar = new Button { Text = "Voltar", BackgroundColor = Colors.Gray, TextColor = Colors.White };
        voltar.Clicked += BtnVoltar_Clicked;

        var main = new VerticalStackLayout { Spacing = 10, Padding = 10 };
        main.Add(top);
        main.Add(resultadosList);
        main.Add(voltar);

        Content = main;
    }

    private async void BtnPesquisar_Clicked(object? sender, EventArgs e)
    {
        var termo = txtPesquisa.Text?.Trim();

        if (string.IsNullOrEmpty(termo))
        {
            await DisplayAlert("Aviso", "Informe um termo de pesquisa", "OK");
            return;
        }

        var todos = await ProcessoService.GetProcessosAsync(null);
        var resultados = todos.Where(p => p.NomeProcesso?.Contains(termo, StringComparison.OrdinalIgnoreCase) == true).ToList();

        resultadosList.ItemsSource = resultados;
    }

    private async void Detalhes_Clicked(object? sender, EventArgs e)
    {
        var processo = (sender as Button)?.BindingContext as Processo;

        if (processo != null)
        {
            ProcessoService.SelectedProcesso = processo;
            await Shell.Current.GoToAsync("processdetail");
        }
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
            await DisplayAlert("Erro", "Documento não encontrado", "OK");
        }
    }

    private async void BtnVoltar_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Protegida");
    }
}
