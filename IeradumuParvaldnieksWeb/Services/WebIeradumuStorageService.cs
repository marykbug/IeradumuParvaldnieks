using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksWeb.Models;
using Microsoft.JSInterop;
namespace IeradumuParvaldnieksWeb.Services
{
    public class WebIeradumuStorageService
    {
        private readonly IJSRuntime jsRuntime;
        public WebIeradumuStorageService(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async Task<List<IeradumsDataModel>> IegutVisusIeradumusAsync()
        {
            List<IeradumsDataModel>? ieradumi =
                await jsRuntime.InvokeAsync<List<IeradumsDataModel>>(
                    "ieradumuStorage.iegutVisusIeradumus"
                );

            return ieradumi ?? new List<IeradumsDataModel>();
        }

        public async Task<IeradumsDataModel?> IegutIeradumuAsync(Guid id)
        {
            return await jsRuntime.InvokeAsync<IeradumsDataModel?>(
                "ieradumuStorage.iegutIeradumu",
                id
            );
        }

        public async Task SaglabatIeradumuAsync(
            IeradumsDataModel ieradums)
        {
            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.saglabatIeradumu",
                ieradums
            );
        }

        public async Task SaglabatIeradumuUnIzmainuAsync(
            IeradumsDataModel ieradums,
            IeradumuPendingChange izmaina)
        {
            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.saglabatIeradumuUnIzmainu",
                ieradums,
                izmaina
            );
        }

        public async Task AizvietotIeradumusAsync(
            IEnumerable<IeradumsDataModel> ieradumi)
        {
            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.aizvietotIeradumus",
                ieradumi
            );
        }

        public async Task<List<IeradumuPendingChange>>
            IegutGaidosasIzmainasAsync()
        {
            List<IeradumuPendingChange>? izmainas =
                await jsRuntime.InvokeAsync<List<IeradumuPendingChange>>(
                    "ieradumuStorage.iegutGaidosasIzmainas"
                );

            return izmainas ??
                   new List<IeradumuPendingChange>();
        }

        public async Task PievienotGaidosuIzmainuAsync(
            IeradumuPendingChange izmaina)
        {
            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.pievienotGaidosuIzmainu",
                izmaina
            );
        }

        public async Task NonemtGaidosuIzmainuAsync(Guid id)
        {
            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.nonemtGaidosuIzmainu",
                id
            );
        }
    }
}