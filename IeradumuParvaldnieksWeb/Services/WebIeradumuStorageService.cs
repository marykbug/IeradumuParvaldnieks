using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksWeb.Models;
using Microsoft.JSInterop;

namespace IeradumuParvaldnieksWeb.Services
{
    public class WebIeradumuStorageService
    {
        private readonly IJSRuntime jsRuntime;
        private readonly WebAuthStateService authState;

        public WebIeradumuStorageService(
            IJSRuntime jsRuntime,
            WebAuthStateService authState)
        {
            this.jsRuntime = jsRuntime;
            this.authState = authState;
        }

        public async Task<List<IeradumsDataModel>>
            IegutVisusIeradumusAsync()
        {
            string lietotajsId = IegutLietotajaId();

            List<IeradumsDataModel>? ieradumi =
                await jsRuntime.InvokeAsync<List<IeradumsDataModel>>(
                    "ieradumuStorage.iegutVisusIeradumus",
                    lietotajsId
                );

            return ieradumi ??
                   new List<IeradumsDataModel>();
        }

        public async Task<IeradumsDataModel?>
            IegutIeradumuAsync(Guid id)
        {
            string lietotajsId = IegutLietotajaId();

            return await jsRuntime.InvokeAsync<IeradumsDataModel?>(
                "ieradumuStorage.iegutIeradumu",
                id,
                lietotajsId
            );
        }

        public async Task SaglabatIeradumuAsync(
            IeradumsDataModel ieradums)
        {
            string lietotajsId = IegutLietotajaId();

            SagatavotIeradumu(
                ieradums,
                lietotajsId
            );

            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.saglabatIeradumu",
                ieradums,
                lietotajsId
            );
        }

        public async Task SaglabatIeradumuUnIzmainuAsync(
            IeradumsDataModel ieradums,
            IeradumuPendingChange izmaina)
        {
            string lietotajsId = IegutLietotajaId();

            SagatavotIeradumu(
                ieradums,
                lietotajsId
            );

            SagatavotIzmainu(
                izmaina,
                lietotajsId
            );

            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.saglabatIeradumuUnIzmainu",
                ieradums,
                izmaina,
                lietotajsId
            );
        }

        public async Task AizvietotIeradumusAsync(
            IEnumerable<IeradumsDataModel> ieradumi)
        {
            string lietotajsId = IegutLietotajaId();

            List<IeradumsDataModel> saraksts =
                ieradumi.ToList();

            foreach (IeradumsDataModel ieradums in saraksts)
            {
                SagatavotIeradumu(
                    ieradums,
                    lietotajsId
                );
            }

            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.aizvietotIeradumus",
                saraksts,
                lietotajsId
            );
        }

        public async Task<List<IeradumuPendingChange>>
            IegutGaidosasIzmainasAsync()
        {
            string lietotajsId = IegutLietotajaId();

            List<IeradumuPendingChange>? izmainas =
                await jsRuntime.InvokeAsync<List<IeradumuPendingChange>>(
                    "ieradumuStorage.iegutGaidosasIzmainas",
                    lietotajsId
                );

            return izmainas ??
                   new List<IeradumuPendingChange>();
        }

        public async Task PievienotGaidosuIzmainuAsync(
            IeradumuPendingChange izmaina)
        {
            string lietotajsId = IegutLietotajaId();

            SagatavotIzmainu(
                izmaina,
                lietotajsId
            );

            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.pievienotGaidosuIzmainu",
                izmaina,
                lietotajsId
            );
        }

        public async Task NonemtGaidosuIzmainuAsync(
            Guid id)
        {
            string lietotajsId = IegutLietotajaId();

            await jsRuntime.InvokeVoidAsync(
                "ieradumuStorage.nonemtGaidosuIzmainu",
                id,
                lietotajsId
            );
        }

        private string IegutLietotajaId()
        {
            if (!authState.IrAutentificets ||
                authState.LietotajsId == null)
            {
                throw new InvalidOperationException(
                    "Lietotājs nav autentificēts."
                );
            }

            return authState.LietotajsId.Value
                .ToString();
        }

        private static void SagatavotIeradumu(
            IeradumsDataModel ieradums,
            string lietotajsId)
        {
            if (string.IsNullOrWhiteSpace(
                ieradums.LietotajsID))
            {
                ieradums.LietotajsID =
                    lietotajsId;

                return;
            }

            if (!ieradums.LietotajsID.Equals(
                lietotajsId,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Ieradums nepieder pašreizējam lietotājam."
                );
            }
        }

        private static void SagatavotIzmainu(
            IeradumuPendingChange izmaina,
            string lietotajsId)
        {
            if (string.IsNullOrWhiteSpace(
                izmaina.LietotajsID))
            {
                izmaina.LietotajsID =
                    lietotajsId;

                return;
            }

            if (!izmaina.LietotajsID.Equals(
                lietotajsId,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Izmaiņa nepieder pašreizējam lietotājam."
                );
            }
        }
    }
}