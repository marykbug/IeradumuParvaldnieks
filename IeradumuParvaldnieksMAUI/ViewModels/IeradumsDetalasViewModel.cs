using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Services;
using IeradumuParvaldnieksMAUI.Views;
using IeradumuParvaldnieksMAUI.Models;
using System.ComponentModel;
namespace IeradumuParvaldnieksMAUI.ViewModels
{
    public partial class IeradumsDetalasViewModel : INotifyPropertyChanged
    {
        private readonly APIIeradumuService apiService;
        private readonly IIeradumuStorageService storageService;
        private readonly IeradumuSyncService syncService;
        private bool darbibaNotiek;
        public Ieradums Ieradums { get; set; }
        public Command AtzimetKaIzpildituCommand { get; }
        public Command ArhivetCommand { get; }
        public Command LabotCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public IeradumsDetalasViewModel(Ieradums ieradums, APIIeradumuService apiService)
        {
            Ieradums = ieradums;
            this.apiService = apiService;
            storageService = new JSONIeradumuStorageService();
            syncService = new IeradumuSyncService(apiService, storageService);
            AtzimetKaIzpildituCommand = new Command(AtzimetKaIzpilditu, () => !darbibaNotiek && VarIzpilditSodien);
            ArhivetCommand = new Command(Arhivet, () => !darbibaNotiek && Ieradums.Status == IeradumuStatus.Aktivs);
            LabotCommand = new Command(Labot, () => !darbibaNotiek && Ieradums.Status == IeradumuStatus.Aktivs);
        }
        public string IzpilditsSodien => Ieradums.IzpilditsSodien;
        public bool IrIzpildesDienaSodien
        {
            get
            {
                DateOnly sodien = DateOnly.FromDateTime(DateTime.Today);
                return Ieradums.IrIzpildesDiena(sodien);
            }
        }
        public bool VarIzpilditSodien
        {
            get
            {
                return IrIzpildesDienaSodien && !Ieradums.IrIzpilditsSodien();
            }
        }
        public string IzpildesPogasTeksts
        {
            get
            {
                if (!IrIzpildesDienaSodien)
                    return "Šodien nav plānots";
                if (Ieradums.IrIzpilditsSodien())
                    return "Jau izpildīts šodien";
                return "Atzīmēt kā izpildītu";
            }
        }
        private async void AtzimetKaIzpilditu()
        {
            if (darbibaNotiek || !VarIzpilditSodien)
                return;
            darbibaNotiek = true;
            AtjaunotKomandas();
            try
            {
                DateOnly sodien = DateOnly.FromDateTime(DateTime.Today);
                Ieradums.AtzimetKaIzpilditu(sodien);
                await SaglabatIeradumuLokaliAsync();
                IeradumuPendingChange izmaina = new()
                {
                    IeradumsId = Ieradums.Id,
                    Veids = IeradumuIzmainuVeids.Izpildit,
                    LietotajsID = Ieradums.LietotajsID,
                    IzpildesDatums = sodien
                };
                await storageService.PievienotPendingChangeAsync(izmaina);
                AtjaunotSaskarni();
                _ = SinhronizetFonāAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kļūda", ex.Message, "Labi");
            }
            finally
            {
                darbibaNotiek = false;
                AtjaunotKomandas();
            }
        }
        private async void Arhivet()
        {
            if (darbibaNotiek || Ieradums.Status != IeradumuStatus.Aktivs)
                return;
            darbibaNotiek = true;
            AtjaunotKomandas();
            try
            {
                Ieradums.Arhivet();
                await SaglabatIeradumuLokaliAsync();

                IeradumuPendingChange izmaina = new()
                {
                    IeradumsId = Ieradums.Id,
                    Veids = IeradumuIzmainuVeids.Arhivet,
                    LietotajsID = Ieradums.LietotajsID
                };

                await storageService.PievienotPendingChangeAsync(izmaina);
                _ = SinhronizetFonāAsync();
                await Shell.Current.Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kļūda", ex.Message, "Labi");
            }
            finally
            {
                darbibaNotiek = false;
                AtjaunotKomandas();
            }
        }
        private async void Labot()
        {
            if (darbibaNotiek)
                return;
            await Shell.Current.Navigation.PushAsync(
                new IeradumsForma(Ieradums, apiService)
            );
        }
        private async Task SaglabatIeradumuLokaliAsync()
        {
            List<Ieradums> ieradumi = await storageService.IeladetAsync();
            int indekss = ieradumi.FindIndex(x => x.Id == Ieradums.Id);
            if (indekss >= 0)
                ieradumi[indekss] = Ieradums;
            else
                ieradumi.Add(Ieradums);
            await storageService.SaglabatAsync(ieradumi);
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
                System.Diagnostics.Debug.WriteLine("Sinhronizācijas kļūda: " + ex.Message);
            }
        }
        public async Task AtjaunotDatusAsync()
        {
            try
            {
                List<Ieradums> ieradumi = await storageService.IeladetAsync();
                Ieradums? atjaunotais = ieradumi.FirstOrDefault(x => x.Id == Ieradums.Id);
                if (atjaunotais == null)
                {
                    await Shell.Current.DisplayAlertAsync("Kļūda", "Ieradums nav atrasts.", "Labi");
                    return;
                }
                Ieradums = atjaunotais;
                AtjaunotSaskarni();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kļūda", ex.Message, "Labi");
            }
        }
        private void AtjaunotSaskarni()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Ieradums)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IzpilditsSodien)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IrIzpildesDienaSodien)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VarIzpilditSodien)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IzpildesPogasTeksts)));
            AtjaunotKomandas();
        }
        private void AtjaunotKomandas()
        {
            AtzimetKaIzpildituCommand.ChangeCanExecute();
            ArhivetCommand.ChangeCanExecute();
            LabotCommand.ChangeCanExecute();
        }
    }
}
