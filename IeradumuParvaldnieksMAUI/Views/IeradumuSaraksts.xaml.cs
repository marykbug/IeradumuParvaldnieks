using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.ViewModels;
namespace IeradumuParvaldnieksMAUI.Views;
public partial class IeradumuSaraksts : ContentPage
{
    private bool ieladeNotiek;

    public IeradumuSaraksts()
    {
        InitializeComponent();
        BindingContext = new IeradumuSarakstsViewModel();
    }

    private async void IeradumsSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0 &&
            e.CurrentSelection[0] is Ieradums ieradums &&
            BindingContext is IeradumuSarakstsViewModel viewModel)
        {
            await Navigation.PushAsync(
                new IeradumsDetalas(
                    ieradums,
                    viewModel.ApiService
                )
            );

            if (sender is CollectionView collectionView)
            {
                collectionView.SelectedItem = null;
            }
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (ieladeNotiek)
        {
            return;
        }

        ieladeNotiek = true;

        try
        {
            if (BindingContext is IeradumuSarakstsViewModel viewModel)
            {
                await viewModel.IeladetDatusAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Kļūda",
                "Lietotni neizdevās inicializēt: " + ex.Message,
                "Labi"
            );
        }
        finally
        {
            ieladeNotiek = false;
        }
    }
}