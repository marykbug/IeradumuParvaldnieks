using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IeradumuParvaldnieksDataModels;

namespace IeradumuParvaldnieksMAUI.Services
{
    public class MauiAuthService
    {
        private const string TokenKey = "auth_token";
        private const string LietotajsIdKey = "auth_user_id";
        private const string LietotajvardsKey = "auth_username";
        private const string DerigsLidzKey = "auth_expires_at";

        private readonly HttpClient httpClient;

        private MauiAuthService()
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri(
                    "http://localhost:5118/"
                ),
                Timeout = TimeSpan.FromSeconds(5)
            };
        }

        public static MauiAuthService Shared { get; } =
            new MauiAuthService();

        public bool IrInicializets { get; private set; }

        public bool IrAutentificets =>
            !string.IsNullOrWhiteSpace(Token) &&
            LietotajsId != null &&
            DerigsLidz > DateTimeOffset.UtcNow;

        public string? Token { get; private set; }

        public Guid? LietotajsId { get; private set; }

        public string Lietotajvards { get; private set; } = "";

        public DateTimeOffset? DerigsLidz { get; private set; }

        public async Task InicializetAsync()
        {
            if (IrInicializets)
            {
                return;
            }

            try
            {
                string? token =
                    await SecureStorage.Default.GetAsync(
                        TokenKey
                    );

                string? lietotajsId =
                    await SecureStorage.Default.GetAsync(
                        LietotajsIdKey
                    );

                string? lietotajvards =
                    await SecureStorage.Default.GetAsync(
                        LietotajvardsKey
                    );

                string? derigsLidz =
                    await SecureStorage.Default.GetAsync(
                        DerigsLidzKey
                    );

                if (!string.IsNullOrWhiteSpace(token) &&
                    Guid.TryParse(
                        lietotajsId,
                        out Guid id
                    ) &&
                    DateTimeOffset.TryParse(
                        derigsLidz,
                        out DateTimeOffset termins
                    ) &&
                    termins > DateTimeOffset.UtcNow)
                {
                    Token = token;
                    LietotajsId = id;
                    Lietotajvards =
                        lietotajvards ?? "";

                    DerigsLidz = termins;
                }
                else
                {
                    await NotiritAsync();
                }
            }
            catch
            {
                await NotiritAsync();
            }

            IrInicializets = true;
        }

        public async Task RegistretAsync(
            string lietotajvards,
            string parole)
        {
            RegistracijaDataModel modelis =
                new RegistracijaDataModel
                {
                    Lietotajvards =
                        lietotajvards.Trim(),

                    Parole =
                        parole
                };

            using HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    "api/auth/register",
                    modelis
                );

            await ParbauditAtbildiAsync(response);
        }

        public async Task IelogotiesAsync(
            string lietotajvards,
            string parole)
        {
            IelogosanaDataModel modelis =
                new IelogosanaDataModel
                {
                    Lietotajvards =
                        lietotajvards.Trim(),

                    Parole =
                        parole
                };

            using HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    "api/auth/login",
                    modelis
                );

            await ParbauditAtbildiAsync(response);

            AutentifikacijasAtbildeDataModel? atbilde =
                await response.Content
                    .ReadFromJsonAsync<
                        AutentifikacijasAtbildeDataModel>();

            if (atbilde == null ||
                string.IsNullOrWhiteSpace(atbilde.Token))
            {
                throw new InvalidOperationException(
                    "Neizdevās saņemt autentifikācijas datus."
                );
            }

            Token =
                atbilde.Token;

            LietotajsId =
                atbilde.LietotajsId;

            Lietotajvards =
                atbilde.Lietotajvards;

            DerigsLidz =
                atbilde.DerigsLidz;

            await SecureStorage.Default.SetAsync(
                TokenKey,
                atbilde.Token
            );

            await SecureStorage.Default.SetAsync(
                LietotajsIdKey,
                atbilde.LietotajsId.ToString()
            );

            await SecureStorage.Default.SetAsync(
                LietotajvardsKey,
                atbilde.Lietotajvards
            );

            await SecureStorage.Default.SetAsync(
                DerigsLidzKey,
                atbilde.DerigsLidz.ToString("O")
            );

            IrInicializets = true;
        }

        public async Task IzietAsync()
        {
            await NotiritAsync();

            IrInicializets = true;
        }

        private Task NotiritAsync()
        {
            SecureStorage.Default.Remove(TokenKey);
            SecureStorage.Default.Remove(LietotajsIdKey);
            SecureStorage.Default.Remove(LietotajvardsKey);
            SecureStorage.Default.Remove(DerigsLidzKey);

            Token = null;
            LietotajsId = null;
            Lietotajvards = "";
            DerigsLidz = null;

            return Task.CompletedTask;
        }

        private static async Task ParbauditAtbildiAsync(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string saturs =
                await response.Content.ReadAsStringAsync();

            string kluda =
                "API pieprasījums neizdevās.";

            if (!string.IsNullOrWhiteSpace(saturs))
            {
                try
                {
                    using JsonDocument dokuments =
                        JsonDocument.Parse(saturs);

                    foreach (
                        JsonProperty property
                        in dokuments.RootElement
                            .EnumerateObject())
                    {
                        if (property.Name.Equals(
                            "Kluda",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            kluda =
                                property.Value.GetString()
                                ?? kluda;

                            break;
                        }
                    }
                }
                catch
                {
                    kluda = saturs;
                }
            }

            if (response.StatusCode ==
                HttpStatusCode.Unauthorized)
            {
                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(kluda)
                        ? "Nepareizs lietotājvārds vai parole."
                        : kluda
                );
            }

            throw new InvalidOperationException(
                kluda
            );
        }
    }
}