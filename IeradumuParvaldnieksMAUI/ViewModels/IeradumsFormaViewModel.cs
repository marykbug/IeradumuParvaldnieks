using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Services;
using IeradumuParvaldnieksMAUI.Models;
using System.ComponentModel;
namespace IeradumuParvaldnieksMAUI.ViewModels
{
    public partial class IeradumsFormaViewModel : INotifyPropertyChanged
    {
        private readonly IIeradumuStorageService storageService;
        private readonly IeradumuSyncService syncService;
        private readonly Ieradums? ieradums;
        private readonly string lietotajsID;
        private bool saglabasanaNotiek;
        public event PropertyChangedEventHandler? PropertyChanged;
        public string Nosaukums { get; set; }
        public string Apraksts { get; set; }
        public bool Pirmdiena { get; set; }
        public bool Otrdiena { get; set; }
        public bool Tresdiena { get; set; }
        public bool Ceturtdiena { get; set; }
        public bool Piektdiena { get; set; }
        public bool Sestdiena { get; set; }
        public bool Svetdiena { get; set; }
        private IeradumuAtkartosana atkartosana;
        public IeradumuAtkartosana Atkartosana
        {
            get => atkartosana;
            set
            {
                atkartosana = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Atkartosana)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RaditNedelasDienas)));
            }
        }
        private DateTime sakumaDatums = DateTime.Today;
        public DateTime SakumaDatums
        {
            get => sakumaDatums;
            set
            {
                if (sakumaDatums != value)
                {
                    sakumaDatums = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SakumaDatums)));
                }
            }
        }
        public bool RaditNedelasDienas => Atkartosana == IeradumuAtkartosana.Nedela;
        public IeradumuAtkartosana[] AtkartosanasVeidi { get; } = Enum.GetValues<IeradumuAtkartosana>();
        public Command SaglabatCommand { get; }
        public IeradumsFormaViewModel(APIIeradumuService apiService, string lietotajsID)
        {
            storageService = new JSONIeradumuStorageService();
            syncService = new IeradumuSyncService(apiService, storageService);
            this.lietotajsID = lietotajsID;
            Nosaukums = "";
            Apraksts = "";
            Atkartosana = IeradumuAtkartosana.Diena;
            SaglabatCommand = new Command(Saglabat, () => !saglabasanaNotiek);
        }
        public IeradumsFormaViewModel(Ieradums ieradums, APIIeradumuService apiService)
        {
            storageService = new JSONIeradumuStorageService();
            syncService = new IeradumuSyncService(apiService, storageService);
            this.ieradums = ieradums;
            lietotajsID = ieradums.LietotajsID;
            Nosaukums = ieradums.Nosaukums;
            Apraksts = ieradums.Apraksts;
            Atkartosana = ieradums.Atkartosana;
            SakumaDatums = ieradums.SakumaDatums.ToDateTime(TimeOnly.MinValue);
            foreach (NedelasDienas diena in ieradums.NedelasDienas)
            {
                switch (diena)
                {
                    case NedelasDienas.Pirmdiena: Pirmdiena = true; break;
                    case NedelasDienas.Otrdiena: Otrdiena = true; break;
                    case NedelasDienas.Tresdiena: Tresdiena = true; break;
                    case NedelasDienas.Ceturtdiena: Ceturtdiena = true; break;
                    case NedelasDienas.Piektdiena: Piektdiena = true; break;
                    case NedelasDienas.Sestdiena: Sestdiena = true; break;
                    case NedelasDienas.Svetdiena: Svetdiena = true; break;
                }
            }
            SaglabatCommand = new Command(Saglabat, () => !saglabasanaNotiek);
        }
        private List<NedelasDienas> IegutIzveletasDienas()
        {
            List<NedelasDienas> dienas = new();
            if (Atkartosana != IeradumuAtkartosana.Nedela) return dienas;
            if (Pirmdiena) dienas.Add(NedelasDienas.Pirmdiena);
            if (Otrdiena) dienas.Add(NedelasDienas.Otrdiena);
            if (Tresdiena) dienas.Add(NedelasDienas.Tresdiena);
            if (Ceturtdiena) dienas.Add(NedelasDienas.Ceturtdiena);
            if (Piektdiena) dienas.Add(NedelasDienas.Piektdiena);
            if (Sestdiena) dienas.Add(NedelasDienas.Sestdiena);
            if (Svetdiena) dienas.Add(NedelasDienas.Svetdiena);
            return dienas;
        }
        private async void Saglabat()
        {
            if (saglabasanaNotiek) return;
            saglabasanaNotiek = true;
            SaglabatCommand.ChangeCanExecute();
            try
            {
                List<NedelasDienas> dienas = IegutIzveletasDienas();
                if (string.IsNullOrWhiteSpace(Nosaukums) || string.IsNullOrWhiteSpace(Apraksts))
                {
                    await Shell.Current.DisplayAlertAsync("Kļūda", "Aizpildi ieraduma nosaukumu un aprakstu.", "Labi");
                    return;
                }
                if (Atkartosana == IeradumuAtkartosana.Nedela && dienas.Count == 0)
                {
                    await Shell.Current.DisplayAlertAsync("Kļūda", "Jāizvēlas vismaz viena nedēļas diena.", "Labi");
                    return;
                }
                DateOnly datums = DateOnly.FromDateTime(SakumaDatums);
                bool jauns = ieradums == null;
                Ieradums saglabajamais;
                if (jauns)
                {
                    saglabajamais = new Ieradums(Guid.NewGuid(), Nosaukums, lietotajsID, Apraksts, Atkartosana, dienas, datums);
                }
                else
                {
                    ieradums!.Labot(Nosaukums, Apraksts, Atkartosana, dienas, datums);
                    saglabajamais = ieradums;
                }
                List<Ieradums> ieradumi = await storageService.IeladetAsync();
                int indekss = ieradumi.FindIndex(x => x.Id == saglabajamais.Id);
                if (indekss >= 0)
                    ieradumi[indekss] = saglabajamais;
                else
                    ieradumi.Add(saglabajamais);
                await storageService.SaglabatAsync(ieradumi);
                IeradumuPendingChange izmaina = new()
                {
                    IeradumsId = saglabajamais.Id,
                    Veids = jauns ? IeradumuIzmainuVeids.Izveidot : IeradumuIzmainuVeids.Labot,
                    LietotajsID = saglabajamais.LietotajsID,
                    Nosaukums = saglabajamais.Nosaukums,
                    Apraksts = saglabajamais.Apraksts,
                    Atkartosana = saglabajamais.Atkartosana.ToString(),
                    NedelasDienas = dienas.Select(x => x.ToString()).ToList(),
                    SakumaDatums = datums
                };
                await storageService.PievienotPendingChangeAsync(izmaina);
                string pazinojums;
                if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                {
                    try
                    {
                        bool sinhronizets = await syncService.SinhronizetAsync();

                        pazinojums = sinhronizets
                            ? "Ieradums saglabāts un veiksmīgi sinhronizēts ar serveri."
                            : "Ieradums saglabāts ierīcē. API pašlaik nav pieejams. Sinhronizācija notiks vēlāk.";
                    }
                    catch (Exception ex)
                    {
                        pazinojums = "Ieradums saglabāts ierīcē, bet sinhronizācija neizdevās: " + ex.Message;
                    }
                }
                else
                {
                    pazinojums = "Ieradums saglabāts ierīcē. Sinhronizācija notiks, kad būs pieejams API.";
                }
                await Shell.Current.DisplayAlertAsync("Saglabāts", pazinojums, "Labi");
                await Shell.Current.Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kļūda", ex.Message, "Labi");
            }
            finally
            {
                saglabasanaNotiek = false;
                SaglabatCommand.ChangeCanExecute();
            }
        }
    }
}
