using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Services;
using IeradumuParvaldnieksMAUI.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
namespace IeradumuParvaldnieksMAUI.ViewModels
{
    public partial class ArhivetieIeradumiViewModel : INotifyPropertyChanged
    {
        private readonly APIIeradumuService apiService;
        private readonly IIeradumuStorageService storageService;
        private readonly IeradumuSyncService syncService;
        private bool darbibaNotiek;
        public ObservableCollection<Ieradums> ArhivetieIeradumi { get; set; }
        public Command<Ieradums> AtjaunotCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public ArhivetieIeradumiViewModel(APIIeradumuService apiService)
        {
            this.apiService = apiService;
            storageService = new JSONIeradumuStorageService();
            syncService = new IeradumuSyncService(apiService, storageService);
            ArhivetieIeradumi = new ObservableCollection<Ieradums>();
            AtjaunotCommand = new Command<Ieradums>(Atjaunot, _ => !darbibaNotiek);
        }
        public async Task IeladetDatusAsync()
        {
            try
            {
                List<Ieradums> visiIeradumi = await storageService.IeladetAsync();
                AtjaunotArhivetoSarakstu(visiIeradumi);
                if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                {
                    await syncService.SinhronizetAsync();
                    visiIeradumi = await storageService.IeladetAsync();
                    AtjaunotArhivetoSarakstu(visiIeradumi);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Kļūda",
                    "Neizdevās ielādēt arhivētos ieradumus: " + ex.Message,
                    "Labi"
                );
            }
        }
        private void AtjaunotArhivetoSarakstu(List<Ieradums> visiIeradumi)
        {
            ArhivetieIeradumi.Clear();
            foreach (Ieradums ieradums in visiIeradumi)
            {
                if (ieradums.Status == IeradumuStatus.Arhivets)
                    ArhivetieIeradumi.Add(ieradums);
            }
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(ArhivetieIeradumi))
            );
        }
        private async void Atjaunot(Ieradums ieradums)
        {
            if (darbibaNotiek || ieradums == null)
                return;
            darbibaNotiek = true;
            AtjaunotCommand.ChangeCanExecute();
            try
            {
                ieradums.AtjaunotNoArhiva();
                List<Ieradums> visiIeradumi = await storageService.IeladetAsync();
                int indekss = visiIeradumi.FindIndex(x => x.Id == ieradums.Id);
                if (indekss >= 0)
                    visiIeradumi[indekss] = ieradums;
                else
                    visiIeradumi.Add(ieradums);
                await storageService.SaglabatAsync(visiIeradumi);
                IeradumuPendingChange izmaina = new()
                {
                    IeradumsId = ieradums.Id,
                    Veids = IeradumuIzmainuVeids.Atjaunot,
                    LietotajsID = ieradums.LietotajsID
                };
                await storageService.PievienotPendingChangeAsync(izmaina);
                ArhivetieIeradumi.Remove(ieradums);
                _ = SinhronizetFonāAsync();
                await Shell.Current.DisplayAlertAsync(
                    "Atjaunots",
                    "Ieradums veiksmīgi atjaunots. Izmaiņas tiks sinhronizētas ar serveri.",
                    "Labi"
                );
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Kļūda",
                    ex.Message,
                    "Labi"
                );
            }
            finally
            {
                darbibaNotiek = false;
                AtjaunotCommand.ChangeCanExecute();
            }
        }
        private async Task SinhronizetFonāAsync()
        {
            try
            {
                if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                    await syncService.SinhronizetAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Sinhronizācijas kļūda: " + ex.Message
                );
            }
        }
    }
}