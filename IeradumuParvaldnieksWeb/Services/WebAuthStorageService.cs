using IeradumuParvaldnieksDataModels;
using Microsoft.JSInterop;
namespace IeradumuParvaldnieksWeb.Services
{
    public class WebAuthStorageService
    {
        private readonly IJSRuntime jsRuntime;

        public WebAuthStorageService(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        // Saglabā autentifikācijas datus pārlūkprogrammā.
        public async Task SaglabatAsync(
            AutentifikacijasAtbildeDataModel dati)
        {
            await jsRuntime.InvokeVoidAsync(
                "authStorage.saveAuth",
                dati
            );
        }

        // Iegūst saglabātos autentifikācijas datus.
        public async Task<AutentifikacijasAtbildeDataModel?>
            IegutAsync()
        {
            return await jsRuntime.InvokeAsync<
                AutentifikacijasAtbildeDataModel?>(
                    "authStorage.getAuth"
                );
        }

        // Pārbauda autentifikācijas sesijas derīgumu.
        public async Task<bool> IrDerigaSesijaAsync()
        {
            return await jsRuntime.InvokeAsync<bool>(
                "authStorage.isSessionValid"
            );
        }

        // Dzēš autentifikācijas datus.
        public async Task NotiritAsync()
        {
            await jsRuntime.InvokeVoidAsync(
                "authStorage.clearAuth"
            );
        }
    }
}
