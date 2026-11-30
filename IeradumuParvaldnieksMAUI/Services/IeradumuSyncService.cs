using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Models;
namespace IeradumuParvaldnieksMAUI.Services
{
    public class IeradumuSyncService
    {
        private readonly APIIeradumuService apiService;
        private readonly IIeradumuStorageService storageService;
        private readonly SemaphoreSlim syncLock = new(1, 1);
        public IeradumuSyncService(APIIeradumuService apiService, IIeradumuStorageService storageService)
        {
            this.apiService = apiService;
            this.storageService = storageService;
        }
        public async Task<bool> SinhronizetAsync()
        {
            await syncLock.WaitAsync();
            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                    return false;
                List<IeradumuPendingChange> rindas = await storageService.IeladetPendingChangesAsync();
                foreach (IeradumuPendingChange izmaina in rindas.OrderBy(x => x.Izveidots))
                {
                    try
                    {
                        switch (izmaina.Veids)
                        {
                            case IeradumuIzmainuVeids.Izveidot:
                                await IzveidotAsync(izmaina);
                                break;
                            case IeradumuIzmainuVeids.Labot:
                                await LabotAsync(izmaina);
                                break;
                            case IeradumuIzmainuVeids.Izpildit:
                                await IzpilditAsync(izmaina);
                                break;
                            case IeradumuIzmainuVeids.Arhivet:
                                await apiService.ArhivetAsync(izmaina.IeradumsId);
                                break;
                            case IeradumuIzmainuVeids.Atjaunot:
                                await apiService.AtjaunotNoArhivaAsync(izmaina.IeradumsId);
                                break;
                        }
                        await storageService.NonemtPendingChangeAsync(izmaina.Id);
                    }
                    catch (HttpRequestException)
                    {
                        return false;
                    }
                    catch (TaskCanceledException)
                    {
                        return false;
                    }
                }
                List<Ieradums> serveraIeradumi = await apiService.IegutVisusAsync();
                await storageService.SaglabatAsync(serveraIeradumi);
                return true;
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (TaskCanceledException)
            {
                return false;
            }
            finally
            {
                syncLock.Release();
            }
        }
        private async Task IzveidotAsync(IeradumuPendingChange izmaina)
        {
            IzveidotIeradumsDataModel modelis = new()
            {
                Id = izmaina.IeradumsId,
                LietotajsID = izmaina.LietotajsID,
                Nosaukums = izmaina.Nosaukums,
                Apraksts = izmaina.Apraksts,
                Atkartosana = izmaina.Atkartosana,
                NedelasDienas = izmaina.NedelasDienas,
                SakumaDatums = izmaina.SakumaDatums ?? DateOnly.FromDateTime(DateTime.Today)
            };
            await apiService.IzveidotAsync(modelis);
        }
        private async Task LabotAsync(IeradumuPendingChange izmaina)
        {
            LabotIeradumuDataModel modelis = new()
            {
                IeradumsID = izmaina.IeradumsId,
                Nosaukums = izmaina.Nosaukums,
                Apraksts = izmaina.Apraksts,
                Atkartosana = izmaina.Atkartosana,
                NedelasDienas = izmaina.NedelasDienas,
                SakumaDatums = izmaina.SakumaDatums ?? DateOnly.FromDateTime(DateTime.Today)
            };
            await apiService.LabotAsync(izmaina.IeradumsId, modelis);
        }
        private async Task IzpilditAsync(IeradumuPendingChange izmaina)
        {
            AtzimetIzpildiDataModel modelis = new()
            {
                IeradumsID = izmaina.IeradumsId,
                Datums = izmaina.IzpildesDatums ?? DateOnly.FromDateTime(DateTime.Today)
            };
            await apiService.AtzimetKaIzpildituAsync(izmaina.IeradumsId, modelis);
        }
    }
}
