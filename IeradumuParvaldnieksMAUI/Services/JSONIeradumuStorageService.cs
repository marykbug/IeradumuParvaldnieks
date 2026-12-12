using System.Text.Json;
using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Models;

namespace IeradumuParvaldnieksMAUI.Services
{
    public class JSONIeradumuStorageService
        : IIeradumuStorageService
    {
        private readonly JsonSerializerOptions opcijas =
            new()
            {
                WriteIndented = true
            };

        private static readonly SemaphoreSlim datuLock =
            new(1, 1);

        private static readonly SemaphoreSlim pendingLock =
            new(1, 1);

        private static string IegutLietotajaId()
        {
            Guid? lietotajsId =
                MauiAuthService.Shared.LietotajsId;

            if (!MauiAuthService.Shared.IrAutentificets ||
                lietotajsId == null)
            {
                throw new UnauthorizedAccessException(
                    "Lietotājs nav autentificēts."
                );
            }

            return lietotajsId.Value.ToString();
        }

        private static string IegutIeradumuFailaCelu()
        {
            string lietotajsId =
                IegutLietotajaId();

            return Path.Combine(
                FileSystem.AppDataDirectory,
                $"ieradumi_{lietotajsId}.json"
            );
        }

        private static string IegutPendingFailaCelu()
        {
            string lietotajsId =
                IegutLietotajaId();

            return Path.Combine(
                FileSystem.AppDataDirectory,
                $"pendingchanges_{lietotajsId}.json"
            );
        }

        public async Task<List<Ieradums>>
            IeladetAsync()
        {
            await datuLock.WaitAsync();

            try
            {
                string failaCels =
                    IegutIeradumuFailaCelu();

                string lietotajsId =
                    IegutLietotajaId();

                if (!File.Exists(failaCels))
                {
                    return new List<Ieradums>();
                }

                string json =
                    await File.ReadAllTextAsync(
                        failaCels
                    );

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Ieradums>();
                }

                List<IeradumsLocalModel>? saglabatie =
                    JsonSerializer.Deserialize<
                        List<IeradumsLocalModel>>(
                        json,
                        opcijas
                    );

                if (saglabatie == null)
                {
                    return new List<Ieradums>();
                }

                List<Ieradums> ieradumi =
                    new();

                foreach (
                    IeradumsLocalModel modelis
                    in saglabatie)
                {
                    if (!modelis.LietotajsID.Equals(
                            lietotajsId,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    DateOnly sakumaDatums =
                        modelis.SakumaDatums ??
                        DateOnly.FromDateTime(
                            modelis.Izveidots.Date
                        );

                    ieradumi.Add(
                        new Ieradums(
                            modelis.Id,
                            modelis.Nosaukums,
                            modelis.LietotajsID,
                            modelis.Apraksts,
                            modelis.Atkartosana,
                            modelis.NedelasDienas,
                            sakumaDatums,
                            modelis.Status,
                            modelis.Izveidots,
                            modelis.Labots,
                            modelis.IzpildesDatumi
                        )
                    );
                }

                return ieradumi;
            }
            finally
            {
                datuLock.Release();
            }
        }

        public async Task SaglabatAsync(
            IEnumerable<Ieradums> ieradumi)
        {
            await datuLock.WaitAsync();

            try
            {
                string failaCels =
                    IegutIeradumuFailaCelu();

                string lietotajsId =
                    IegutLietotajaId();

                List<IeradumsLocalModel> saglabajamie =
                    new();

                foreach (Ieradums ieradums in ieradumi)
                {
                    if (!ieradums.LietotajsID.Equals(
                            lietotajsId,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Ieradums nepieder pašreizējam lietotājam."
                        );
                    }

                    IeradumsLocalModel modelis =
                        new()
                        {
                            Id =
                                ieradums.Id,

                            LietotajsID =
                                ieradums.LietotajsID,

                            Nosaukums =
                                ieradums.Nosaukums,

                            Apraksts =
                                ieradums.Apraksts,

                            Status =
                                ieradums.Status,

                            Atkartosana =
                                ieradums.Atkartosana,

                            SakumaDatums =
                                ieradums.SakumaDatums,

                            Izveidots =
                                ieradums.Izveidots,

                            Labots =
                                ieradums.Labots
                        };

                    foreach (
                        NedelasDienas diena
                        in ieradums.NedelasDienas)
                    {
                        modelis.NedelasDienas.Add(
                            diena
                        );
                    }

                    foreach (
                        IeradumaIzpilde izpilde
                        in ieradums.Izpildes)
                    {
                        modelis.IzpildesDatumi.Add(
                            izpilde.Datums
                        );
                    }

                    saglabajamie.Add(modelis);
                }

                string json =
                    JsonSerializer.Serialize(
                        saglabajamie,
                        opcijas
                    );

                string pagaiduFails =
                    failaCels + ".tmp";

                await File.WriteAllTextAsync(
                    pagaiduFails,
                    json
                );

                File.Move(
                    pagaiduFails,
                    failaCels,
                    true
                );
            }
            finally
            {
                datuLock.Release();
            }
        }

        private async Task<
            List<IeradumuPendingChange>>
            IeladetPendingBezLockaAsync()
        {
            string pendingFailaCels =
                IegutPendingFailaCelu();

            string lietotajsId =
                IegutLietotajaId();

            if (!File.Exists(pendingFailaCels))
            {
                return new();
            }

            string json =
                await File.ReadAllTextAsync(
                    pendingFailaCels
                );

            if (string.IsNullOrWhiteSpace(json))
            {
                return new();
            }

            List<IeradumuPendingChange> izmainas =
                JsonSerializer.Deserialize<
                    List<IeradumuPendingChange>>(
                    json,
                    opcijas
                ) ?? new();

            return izmainas
                .Where(
                    x => x.LietotajsID.Equals(
                        lietotajsId,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        private async Task SaglabatPendingBezLockaAsync(
            IEnumerable<IeradumuPendingChange> izmainas)
        {
            string pendingFailaCels =
                IegutPendingFailaCelu();

            string lietotajsId =
                IegutLietotajaId();

            List<IeradumuPendingChange> saraksts =
                izmainas.ToList();

            foreach (
                IeradumuPendingChange izmaina
                in saraksts)
            {
                if (string.IsNullOrWhiteSpace(
                    izmaina.LietotajsID))
                {
                    izmaina.LietotajsID =
                        lietotajsId;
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

            string json =
                JsonSerializer.Serialize(
                    saraksts,
                    opcijas
                );

            string pagaiduFails =
                pendingFailaCels + ".tmp";

            await File.WriteAllTextAsync(
                pagaiduFails,
                json
            );

            File.Move(
                pagaiduFails,
                pendingFailaCels,
                true
            );
        }

        public async Task<
            List<IeradumuPendingChange>>
            IeladetPendingChangesAsync()
        {
            await pendingLock.WaitAsync();

            try
            {
                return await
                    IeladetPendingBezLockaAsync();
            }
            finally
            {
                pendingLock.Release();
            }
        }

        public async Task SaglabatPendingChangesAsync(
            IEnumerable<IeradumuPendingChange> izmainas)
        {
            await pendingLock.WaitAsync();

            try
            {
                await SaglabatPendingBezLockaAsync(
                    izmainas
                );
            }
            finally
            {
                pendingLock.Release();
            }
        }

        public async Task PievienotPendingChangeAsync(
            IeradumuPendingChange izmaina)
        {
            await pendingLock.WaitAsync();

            try
            {
                string lietotajsId =
                    IegutLietotajaId();

                if (string.IsNullOrWhiteSpace(
                    izmaina.LietotajsID))
                {
                    izmaina.LietotajsID =
                        lietotajsId;
                }

                if (!izmaina.LietotajsID.Equals(
                        lietotajsId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Izmaiņa nepieder pašreizējam lietotājam."
                    );
                }

                List<IeradumuPendingChange> rindas =
                    await IeladetPendingBezLockaAsync();

                if (!rindas.Any(
                    x => x.Id == izmaina.Id))
                {
                    rindas.Add(izmaina);
                }

                await SaglabatPendingBezLockaAsync(
                    rindas
                );
            }
            finally
            {
                pendingLock.Release();
            }
        }

        public async Task NonemtPendingChangeAsync(
            Guid id)
        {
            await pendingLock.WaitAsync();

            try
            {
                List<IeradumuPendingChange> rindas =
                    await IeladetPendingBezLockaAsync();

                rindas.RemoveAll(
                    x => x.Id == id
                );

                await SaglabatPendingBezLockaAsync(
                    rindas
                );
            }
            finally
            {
                pendingLock.Release();
            }
        }
    }
}