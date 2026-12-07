using System.Text.Json;
using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Models;
namespace IeradumuParvaldnieksMAUI.Services
{
    public class JSONIeradumuStorageService : IIeradumuStorageService
    {
        private readonly string failaCels;
        private readonly string pendingFailaCels;
        private readonly JsonSerializerOptions opcijas = new() { WriteIndented = true };
        private static readonly SemaphoreSlim datuLock = new(1, 1);
        private static readonly SemaphoreSlim pendingLock = new(1, 1);
        public JSONIeradumuStorageService()
        {
            failaCels = Path.Combine(FileSystem.AppDataDirectory, "ieradumi.json");
            pendingFailaCels = Path.Combine(FileSystem.AppDataDirectory, "pendingchanges.json");
        }
        public async Task<List<Ieradums>> IeladetAsync()
        {
            await datuLock.WaitAsync();

            try
            {
                if (!File.Exists(failaCels))
                    return new List<Ieradums>();

                string json = await File.ReadAllTextAsync(failaCels);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<Ieradums>();

                List<IeradumsLocalModel>? saglabatie =
                    JsonSerializer.Deserialize<List<IeradumsLocalModel>>(
                        json,
                        opcijas
                    );

                if (saglabatie == null)
                    return new List<Ieradums>();

                List<Ieradums> ieradumi = new();

                foreach (IeradumsLocalModel modelis in saglabatie)
                {
                    DateOnly sakumaDatums =
                        modelis.SakumaDatums ??
                        DateOnly.FromDateTime(modelis.Izveidots.Date);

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
                List<IeradumsLocalModel> saglabajamie = new();

                foreach (Ieradums ieradums in ieradumi)
                {
                    IeradumsLocalModel modelis = new()
                    {
                        Id = ieradums.Id,
                        LietotajsID = ieradums.LietotajsID,
                        Nosaukums = ieradums.Nosaukums,
                        Apraksts = ieradums.Apraksts,
                        Status = ieradums.Status,
                        Atkartosana = ieradums.Atkartosana,
                        SakumaDatums = ieradums.SakumaDatums,
                        Izveidots = ieradums.Izveidots,
                        Labots = ieradums.Labots
                    };

                    foreach (NedelasDienas diena in ieradums.NedelasDienas)
                        modelis.NedelasDienas.Add(diena);

                    foreach (IeradumaIzpilde izpilde in ieradums.Izpildes)
                        modelis.IzpildesDatumi.Add(izpilde.Datums);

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
        private async Task<List<IeradumuPendingChange>> IeladetPendingBezLockaAsync()
        {
            if (!File.Exists(pendingFailaCels)) return new();
            string json = await File.ReadAllTextAsync(pendingFailaCels);
            if (string.IsNullOrWhiteSpace(json)) return new();
            return JsonSerializer.Deserialize<List<IeradumuPendingChange>>(json, opcijas) ?? new();
        }
        private async Task SaglabatPendingBezLockaAsync(IEnumerable<IeradumuPendingChange> izmainas)
        {
            string json = JsonSerializer.Serialize(izmainas, opcijas);
            string pagaiduFails = pendingFailaCels + ".tmp";
            await File.WriteAllTextAsync(pagaiduFails, json);
            File.Move(pagaiduFails, pendingFailaCels, true);
        }
        public async Task<List<IeradumuPendingChange>> IeladetPendingChangesAsync()
        {
            await pendingLock.WaitAsync();
            try { return await IeladetPendingBezLockaAsync(); }
            finally { pendingLock.Release(); }
        }
        public async Task SaglabatPendingChangesAsync(IEnumerable<IeradumuPendingChange> izmainas)
        {
            await pendingLock.WaitAsync();
            try { await SaglabatPendingBezLockaAsync(izmainas); }
            finally { pendingLock.Release(); }
        }
        public async Task PievienotPendingChangeAsync(IeradumuPendingChange izmaina)
        {
            await pendingLock.WaitAsync();
            try
            {
                List<IeradumuPendingChange> rindas = await IeladetPendingBezLockaAsync();
                if (!rindas.Any(x => x.Id == izmaina.Id)) rindas.Add(izmaina);
                await SaglabatPendingBezLockaAsync(rindas);
            }
            finally { pendingLock.Release(); }
        }
        public async Task NonemtPendingChangeAsync(Guid id)
        {
            await pendingLock.WaitAsync();
            try
            {
                List<IeradumuPendingChange> rindas = await IeladetPendingBezLockaAsync();
                rindas.RemoveAll(x => x.Id == id);
                await SaglabatPendingBezLockaAsync(rindas);
            }
            finally { pendingLock.Release(); }
        }
    }
}