using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using IeradumuParvaldnieksDataModels;

namespace IeradumuParvaldnieksWeb.Services
{
    public class APIIeradumuService
    {
        private readonly HttpClient httpClient;
        private readonly WebAuthStateService authState;

        public APIIeradumuService(
            HttpClient httpClient,
            WebAuthStateService authState)
        {
            this.httpClient = httpClient;
            this.authState = authState;
        }

        public async Task<List<IeradumsDataModel>>
            IegutVisusAsync()
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    "api/ieradumi"
                );

            await ParbauditAtbildi(response);

            List<IeradumsDataModel>? ieradumi =
                await response.Content
                    .ReadFromJsonAsync<List<IeradumsDataModel>>();

            return ieradumi ??
                   new List<IeradumsDataModel>();
        }

        public async Task<IeradumsDataModel?>
            IegutPecIdAsync(Guid id)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    $"api/ieradumi/{id}"
                );

            if (response.StatusCode ==
                HttpStatusCode.NotFound)
            {
                return null;
            }

            await ParbauditAtbildi(response);

            return await response.Content
                .ReadFromJsonAsync<IeradumsDataModel>();
        }

        public async Task<IeradumsDataModel>
            IzveidotAsync(
                IzveidotIeradumsDataModel modelis)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    "api/ieradumi",
                    modelis
                );

            await ParbauditAtbildi(response);

            IeradumsDataModel? ieradums =
                await response.Content
                    .ReadFromJsonAsync<IeradumsDataModel>();

            if (ieradums == null)
            {
                throw new InvalidOperationException(
                    "Neizdevās saņemt izveidoto ieradumu."
                );
            }

            return ieradums;
        }

        public async Task LabotAsync(
            Guid id,
            LabotIeradumuDataModel modelis)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.PutAsJsonAsync(
                    $"api/ieradumi/{id}",
                    modelis
                );

            await ParbauditAtbildi(response);
        }

        public async Task ArhivetAsync(Guid id)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.PutAsync(
                    $"api/ieradumi/{id}/arhivet",
                    null
                );

            await ParbauditAtbildi(response);
        }

        public async Task AtzimetKaIzpildituAsync(
            Guid id)
        {
            await AtzimetKaIzpildituAsync(
                id,
                DateOnly.FromDateTime(DateTime.Today)
            );
        }

        public async Task AtzimetKaIzpildituAsync(
            Guid id,
            DateOnly datums)
        {
            await PievienotAutorizacijuAsync();

            AtzimetIzpildiDataModel modelis =
                new AtzimetIzpildiDataModel
                {
                    IeradumsID = id,
                    Datums = datums
                };

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    $"api/ieradumi/{id}/izpildes",
                    modelis
                );

            await ParbauditAtbildi(response);
        }

        public async Task AtjaunotNoArhivaAsync(
            Guid id)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.PutAsync(
                    $"api/ieradumi/{id}/atjaunot",
                    null
                );

            await ParbauditAtbildi(response);
        }

        private async Task PievienotAutorizacijuAsync()
        {
            if (!authState.IrInicializets)
            {
                await authState.InicializetAsync();
            }

            if (!authState.IrAutentificets ||
                string.IsNullOrWhiteSpace(authState.Token))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    null;

                throw new UnauthorizedAccessException(
                    "Lietotājs nav autentificēts."
                );
            }

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    authState.Token
                );
        }

        private static async Task ParbauditAtbildi(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            if (response.StatusCode ==
                HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException(
                    "Autentifikācijas sesija nav derīga."
                );
            }

            if (response.StatusCode ==
                HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException(
                    "Nav atļauts piekļūt šiem datiem."
                );
            }

            string kluda =
                await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(kluda))
            {
                kluda =
                    "API pieprasījums neizdevās.";
            }

            throw new InvalidOperationException(
                kluda
            );
        }
    }
}