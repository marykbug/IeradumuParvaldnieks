using IeradumuParvaldnieksMAUI.Services;

namespace IeradumuParvaldnieksMAUI.Views;

public partial class Register : ContentPage
{
    private bool registracijaNotiek;

    public Register()
    {
        InitializeComponent();
    }

    private async void Registreties_Clicked(
        object sender,
        EventArgs e)
    {
        if (registracijaNotiek)
        {
            return;
        }

        string lietotajvards =
            LietotajvardsEntry.Text?.Trim()
            ?? "";

        string parole =
            ParoleEntry.Text
            ?? "";

        string atkartotaParole =
            AtkartotaParoleEntry.Text
            ?? "";

        KludaLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(
            lietotajvards))
        {
            ParaditKludu(
                "Ievadi lietotājvārdu."
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(parole))
        {
            ParaditKludu(
                "Ievadi paroli."
            );

            return;
        }

        if (parole.Length < 6)
        {
            ParaditKludu(
                "Parolei jābūt vismaz 6 rakstzīmes garai."
            );

            return;
        }

        if (parole != atkartotaParole)
        {
            ParaditKludu(
                "Paroles nesakrīt."
            );

            return;
        }

        registracijaNotiek = true;
        RegistretiesButton.IsEnabled = false;

        try
        {
            await MauiAuthService.Shared
                .RegistretAsync(
                    lietotajvards,
                    parole
                );

            await DisplayAlertAsync(
                "Reģistrācija",
                "Reģistrācija veiksmīga. Tagad vari ielogoties.",
                "Labi"
            );

            await Navigation.PopAsync();
        }
        catch (HttpRequestException)
        {
            ParaditKludu(
                "API pašlaik nav pieejams."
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
            registracijaNotiek = false;
            RegistretiesButton.IsEnabled = true;
        }
    }

    private async void Atpakal_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void ParaditKludu(
        string teksts)
    {
        KludaLabel.Text = teksts;
        KludaLabel.IsVisible = true;
    }
}