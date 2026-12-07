using System.Net;
using System.Net.Http.Json;
using IeradumuParvaldnieksDataModels;

namespace IeradumuParvaldnieksWeb.Services
{
    public class APIIeradumuService
    {
        private readonly HttpClient httpClient;
        public APIIeradumuService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        public async Task<List<IeradumsDataModel>> IegutVisusAsync()
        {
            List<IeradumsDataModel>? ieradumi =
                await httpClient.GetFromJsonAsync<List<IeradumsDataModel>>(
                    "api/ieradumi"
                );
            return ieradumi ?? new List<IeradumsDataModel>();
        }
        public async Task<IeradumsDataModel?> IegutPecIdAsync(Guid id)
        {
            HttpResponseMessage response =
                await httpClient.GetAsync(
                    $"api/ieradumi/{id}"
                );
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            await ParbauditAtbildi(response);
            return await response.Content
                .ReadFromJsonAsync<IeradumsDataModel>();
        }
        public async Task<IeradumsDataModel> IzveidotAsync(
            IzveidotIeradumsDataModel modelis)
        {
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
            HttpResponseMessage response =
                await httpClient.PutAsJsonAsync(
                    $"api/ieradumi/{id}",
                    modelis
                );
            await ParbauditAtbildi(response);
        }
        public async Task ArhivetAsync(Guid id)
        {
            HttpResponseMessage response =
                await httpClient.PutAsync(
                    $"api/ieradumi/{id}/arhivet",
                    null
                );
            await ParbauditAtbildi(response);
        }
        public async Task AtzimetKaIzpildituAsync(Guid id)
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
        private static async Task ParbauditAtbildi(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }
            string kluda =
                await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(kluda))
            {
                kluda = "API pieprasījums neizdevās.";
            }
            throw new InvalidOperationException(kluda);
        }
        public async Task AtjaunotNoArhivaAsync(Guid id)
        {
            HttpResponseMessage response =
                await httpClient.PutAsync(
                    $"api/ieradumi/{id}/atjaunot",
                    null
                );

            await ParbauditAtbildi(response);
        }
    }
}