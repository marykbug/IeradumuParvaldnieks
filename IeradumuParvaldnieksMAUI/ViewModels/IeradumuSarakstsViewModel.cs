using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Services;
using IeradumuParvaldnieksMAUI.Views;
using Microsoft.Maui.Networking;
using Microsoft.Maui.ApplicationModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
namespace IeradumuParvaldnieksMAUI.ViewModels
{
    public partial class IeradumuSarakstsViewModel : INotifyPropertyChanged
    {
        public string PasreizejaisLietotajsID { get; } = "demo-user-1";
        public ObservableCollection<Ieradums> Ieradums { get; set; }
        public ObservableCollection<Ieradums> AktivieIeradumi { get; set; }
        public APIIeradumuService ApiService { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly IIeradumuStorageService storageService;
        private readonly IeradumuSyncService syncService;
        private bool sinhronizacijaNotiek;
        private bool apiNepieejamibasZinaParadita;
        public Command JaunsIeradumsCommand { get; }
        public Command ArhivetieIeradumiCommand { get; }
        public IeradumuSarakstsViewModel()
        {
            ApiService = new APIIeradumuService();
            storageService = new JSONIeradumuStorageService();
            syncService = new IeradumuSyncService(ApiService, storageService);
            Ieradums = new ObservableCollection<Ieradums>();
            AktivieIeradumi = new ObservableCollection<Ieradums>();
            JaunsIeradumsCommand = new Command(JaunsIeradums);
            ArhivetieIeradumiCommand = new Command(AtvertArhivetosIeradumus);
            Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
        }
        public void AtjaunotSarakstu()
        {
            AktivieIeradumi.Clear();
            foreach (Ieradums ieradums in Ieradums)
            {
                if (ieradums.Status == IeradumuStatus.Aktivs)
                    AktivieIeradumi.Add(ieradums);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AktivieIeradumi)));
        }
        private async void JaunsIeradums()
        {
            await Shell.Current.Navigation.PushAsync(new IeradumsForma(ApiService, PasreizejaisLietotajsID));
        }
        private async void AtvertArhivetosIeradumus()
        {
            await Shell.Current.Navigation.PushAsync(new ArhivetieIeradumi(ApiService));
        }
        public async Task IeladetDatusAsync()
        {
            await IeladetLokaliAsync();

            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                await SinhronizetUnAtjaunotAsync();
            }
            else if (!apiNepieejamibasZinaParadita)
            {
                apiNepieejamibasZinaParadita = true;

                await Shell.Current.DisplayAlertAsync(
                    "Bezsaistes režīms",
                    "Nav interneta savienojuma. Lietotne turpinās strādāt.",
                    "Labi"
                );
            }
        }
        private async Task IeladetLokaliAsync()
        {
            try
            {
                List<Ieradums> lokalieIeradumi = await storageService.IeladetAsync();
                Ieradums = new ObservableCollection<Ieradums>(lokalieIeradumi);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Ieradums)));
                AtjaunotSarakstu();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kļūda", "Neizdevās ielādēt lokālos datus: " + ex.Message, "Labi");
            }
        }
        private async Task SinhronizetUnAtjaunotAsync()
        {
            if (sinhronizacijaNotiek)
                return;

            sinhronizacijaNotiek = true;

            try
            {
                bool sinhronizets =
                    await syncService.SinhronizetAsync();

                if (!sinhronizets &&
                    !apiNepieejamibasZinaParadita)
                {
                    apiNepieejamibasZinaParadita = true;

                    await Shell.Current.DisplayAlertAsync(
                        "Bezsaistes režīms",
                        "API pašlaik nav pieejams. Lietotne turpinās strādāt.",
                        "Labi"
                    );
                }

                if (sinhronizets)
                {
                    apiNepieejamibasZinaParadita = false;
                }

                await IeladetLokaliAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Sinhronizācijas kļūda: " + ex.Message
                );
            }
            finally
            {
                sinhronizacijaNotiek = false;
            }
        }
        private async void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
        {
            if (e.NetworkAccess != NetworkAccess.Internet)
                return;

            await MainThread.InvokeOnMainThreadAsync(SinhronizetUnAtjaunotAsync);
        }
    }
}