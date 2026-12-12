using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksKlases;

namespace IeradumuParvaldnieksMAUI.Services
{
    public class APIIeradumuService
    {
        private readonly HttpClient httpClient;

        public APIIeradumuService()
        {
            httpClient = new HttpClient
            {
                BaseAddress =
                    new Uri(
                        "http://localhost:5118/"
                    ),

                Timeout =
                    TimeSpan.FromSeconds(5)
            };
        }

        public async Task<List<Ieradums>>
            IegutVisusAsync()
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    "api/ieradumi"
                );

            await ParbauditAtbildi(response);

            List<IeradumsDataModel>? modeli =
                await response.Content
                    .ReadFromJsonAsync<
                        List<IeradumsDataModel>>();

            List<Ieradums> ieradumi =
                new();

            if (modeli == null)
            {
                return ieradumi;
            }

            foreach (
                IeradumsDataModel modelis
                in modeli)
            {
                Ieradums ieradums =
                    await ParveidotParIeradumuAsync(
                        modelis
                    );

                ieradumi.Add(ieradums);
            }

            return ieradumi;
        }

        public async Task<Ieradums?>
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

            IeradumsDataModel? modelis =
                await response.Content
                    .ReadFromJsonAsync<
                        IeradumsDataModel>();

            if (modelis == null)
            {
                return null;
            }

            return await ParveidotParIeradumuAsync(
                modelis
            );
        }

        public async Task<Ieradums>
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

            IeradumsDataModel? izveidotaisModelis =
                await response.Content
                    .ReadFromJsonAsync<
                        IeradumsDataModel>();

            if (izveidotaisModelis == null)
            {
                throw new InvalidOperationException(
                    "Neizdevās saņemt izveidoto ieradumu."
                );
            }

            return await ParveidotParIeradumuAsync(
                izveidotaisModelis
            );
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

        public async Task ArhivetAsync(
            Guid id)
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
            Guid id,
            AtzimetIzpildiDataModel modelis)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    $"api/ieradumi/{id}/izpildes",
                    modelis
                );

            await ParbauditAtbildi(response);
        }

        public async Task<
            List<IeradumaIzpildeDataModel>>
            IegutIzpildesAsync(Guid id)
        {
            await PievienotAutorizacijuAsync();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    $"api/ieradumi/{id}/izpildes"
                );

            await ParbauditAtbildi(response);

            List<IeradumaIzpildeDataModel>? izpildes =
                await response.Content
                    .ReadFromJsonAsync<
                        List<IeradumaIzpildeDataModel>>();

            return izpildes ??
                   new List<
                       IeradumaIzpildeDataModel>();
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
            MauiAuthService authService =
                MauiAuthService.Shared;

            if (!authService.IrInicializets)
            {
                await authService
                    .InicializetAsync();
            }

            if (!authService.IrAutentificets ||
                string.IsNullOrWhiteSpace(
                    authService.Token))
            {
                httpClient.DefaultRequestHeaders
                    .Authorization = null;

                throw new UnauthorizedAccessException(
                    "Lietotājs nav autentificēts."
                );
            }

            httpClient.DefaultRequestHeaders
                .Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    authService.Token
                );
        }

        private async Task<Ieradums>
            ParveidotParIeradumuAsync(
                IeradumsDataModel modelis)
        {
            if (!Enum.TryParse(
                    modelis.Atkartosana,
                    out IeradumuAtkartosana
                        atkartosana))
            {
                throw new InvalidOperationException(
                    "Nederīgs atkārtošanās veids no API."
                );
            }

            if (!Enum.TryParse(
                    modelis.Status,
                    out IeradumuStatus status))
            {
                throw new InvalidOperationException(
                    "Nederīgs ieraduma statuss no API."
                );
            }

            List<NedelasDienas> nedelasDienas =
                new();

            foreach (
                string diena
                in modelis.NedelasDienas)
            {
                if (Enum.TryParse(
                        diena,
                        out NedelasDienas
                            nedelasDiena))
                {
                    nedelasDienas.Add(
                        nedelasDiena
                    );
                }
            }

            List<IeradumaIzpildeDataModel> izpildes =
                await IegutIzpildesAsync(
                    modelis.Id
                );

            List<DateOnly> izpildesDatumi =
                new();

            foreach (
                IeradumaIzpildeDataModel izpilde
                in izpildes)
            {
                izpildesDatumi.Add(
                    izpilde.Datums
                );
            }

            return new Ieradums(
                modelis.Id,
                modelis.Nosaukums,
                modelis.LietotajsID,
                modelis.Apraksts,
                atkartosana,
                nedelasDienas,
                modelis.SakumaDatums,
                status,
                modelis.Izveidots,
                modelis.Labots,
                izpildesDatumi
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
                await response.Content
                    .ReadAsStringAsync();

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