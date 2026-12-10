using IeradumuParvaldnieksDataModels;
namespace IeradumuParvaldnieksWeb.Services
{
    public class WebAuthStateService
    {
        private readonly WebAuthStorageService storageService;
        private AutentifikacijasAtbildeDataModel? autentifikacija;
        public bool IrInicializets { get; private set; }

        public bool IrAutentificets =>
            autentifikacija != null;

        public Guid? LietotajsId =>
            autentifikacija?.LietotajsId;

        public string Lietotajvards =>
            autentifikacija?.Lietotajvards ?? "";

        public string? Token =>
            autentifikacija?.Token;

        public event Action? StateChanged;

        public WebAuthStateService(
            WebAuthStorageService storageService)
        {
            this.storageService = storageService;
        }

        // Atjauno lietotāja sesiju no pārlūkprogrammas.
        public async Task InicializetAsync()
        {
            if (IrInicializets)
                return;

            bool sesijaDeriga =
                await storageService.IrDerigaSesijaAsync();

            if (sesijaDeriga)
            {
                autentifikacija =
                    await storageService.IegutAsync();
            }

            if (autentifikacija == null)
            {
                await storageService.NotiritAsync();
            }

            IrInicializets = true;

            PazinotParIzmainam();
        }

        // Saglabā veiksmīgi autorizētu lietotāju.
        public async Task SaglabatAutentifikacijuAsync(
            AutentifikacijasAtbildeDataModel dati)
        {
            await storageService.SaglabatAsync(dati);

            autentifikacija = dati;
            IrInicializets = true;

            PazinotParIzmainam();
        }

        // Izraksta lietotāju no sistēmas.
        public async Task IzietAsync()
        {
            await storageService.NotiritAsync();

            autentifikacija = null;
            IrInicializets = true;

            PazinotParIzmainam();
        }

        // Paziņo komponentēm par autentifikācijas izmaiņām.
        private void PazinotParIzmainam()
        {
            StateChanged?.Invoke();
        }
    }
}
