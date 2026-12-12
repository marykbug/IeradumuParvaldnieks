using IeradumuParvaldnieksMAUI.Services;

namespace IeradumuParvaldnieksMAUI.Views;

public partial class Login : ContentPage
{
    private bool inicializets;
    private bool ielogosanasNotiek;

    public Login()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (inicializets)
        {
            return;
        }

        inicializets = true;

        try
        {
            await MauiAuthService.Shared
                .InicializetAsync();

            if (MauiAuthService.Shared
                .IrAutentificets)
            {
                AtvertLietotni();
            }
        }
        catch (Exception ex)
        {
            ParaditKludu(
                "Neizdevās atjaunot sesiju: " +
                ex.Message
            );
        }
    }

    private async void Ielogoties_Clicked(
        object sender,
        EventArgs e)
    {
        if (ielogosanasNotiek)
        {
            return;
        }

        string lietotajvards =
            LietotajvardsEntry.Text?.Trim()
            ?? "";

        string parole =
            ParoleEntry.Text
            ?? "";

        if (string.IsNullOrWhiteSpace(
                lietotajvards) ||
            string.IsNullOrWhiteSpace(parole))
        {
            ParaditKludu(
                "Ievadi lietotājvārdu un paroli."
            );

            return;
        }

        ielogosanasNotiek = true;
        IelogotiesButton.IsEnabled = false;
        PasleptKludu();

        try
        {
            await MauiAuthService.Shared
                .IelogotiesAsync(
                    lietotajvards,
                    parole
                );

            AtvertLietotni();
        }
        catch (HttpRequestException)
        {
            ParaditKludu(
                "API pašlaik nav pieejams. " +
                "Lai ielogotos, nepieciešams savienojums ar API."
            );
        }
        catch (TaskCanceledException)
        {
            ParaditKludu(
                "API neatbild."
            );
        }
        catch (Exception ex)
        {
            ParaditKludu(
                ex.Message
            );
        }
        finally
        {
            ielogosanasNotiek = false;
            IelogotiesButton.IsEnabled = true;
        }
    }

    private async void Registreties_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new Register()
        );
    }

    private void AtvertLietotni()
    {
        if (Application.Current == null ||
            Application.Current.Windows.Count == 0)
        {
            return;
        }

        Application.Current.Windows[0].Page =
            new AppShell();
    }

    private void ParaditKludu(
        string teksts)
    {
        KludaLabel.Text = teksts;
        KludaLabel.IsVisible = true;
    }

    private void PasleptKludu()
    {
        KludaLabel.Text = "";
        KludaLabel.IsVisible = false;
    }
}