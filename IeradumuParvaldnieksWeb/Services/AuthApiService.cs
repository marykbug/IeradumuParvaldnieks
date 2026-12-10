using System.Net.Http.Json;
using System.Text.Json;
using IeradumuParvaldnieksDataModels;

namespace IeradumuParvaldnieksWeb.Services
{
    public class AuthApiService
    {
        private readonly HttpClient httpClient;

        public AuthApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        // Reģistrē jaunu lietotāju
        public async Task RegistretAsync(
            RegistracijaDataModel modelis)
        {
            using HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    "api/auth/register",
                    modelis
                );
            await ParbauditAtbildi(response);
        }

        // Autentificē lietotāju
        public async Task<AutentifikacijasAtbildeDataModel>
            IelogotiesAsync(IelogosanaDataModel modelis)
        {
            using HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    "api/auth/login",
                    modelis
                );

            await ParbauditAtbildi(response);

            AutentifikacijasAtbildeDataModel? atbilde =
                await response.Content
                    .ReadFromJsonAsync<AutentifikacijasAtbildeDataModel>();

            if (atbilde == null)
            {
                throw new InvalidOperationException(
                    "Neizdevās saņemt autentifikācijas datus."
                );
            }
            return atbilde;
        }

        // Pārbauda API atbildi
        private static async Task ParbauditAtbildi(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string saturs =
                await response.Content.ReadAsStringAsync();

            string kluda = "API pieprasījums neizdevās.";

            if (!string.IsNullOrWhiteSpace(saturs))
            {
                try
                {
                    using JsonDocument dokuments =
                        JsonDocument.Parse(saturs);

                    foreach (JsonProperty elements in
                        dokuments.RootElement.EnumerateObject())
                    {
                        if (elements.Name.Equals(
                            "Kluda",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            kluda = elements.Value.GetString()
                                ?? kluda;

                            break;
                        }
                    }
                }
                catch (JsonException)
                {
                    kluda = saturs;
                }
            }
            throw new InvalidOperationException(kluda);
        }
    }
}
