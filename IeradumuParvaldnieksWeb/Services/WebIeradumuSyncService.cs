using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksWeb.Models;

namespace IeradumuParvaldnieksWeb.Services
{
    public class WebIeradumuSyncService
    {
        private readonly APIIeradumuService apiService;
        private readonly WebIeradumuStorageService storageService;
        private readonly SemaphoreSlim syncLock = new(1, 1);

        public WebIeradumuSyncService(
            APIIeradumuService apiService,
            WebIeradumuStorageService storageService)
        {
            this.apiService = apiService;
            this.storageService = storageService;
        }

        public async Task<bool> SinhronizetAsync()
        {
            await syncLock.WaitAsync();

            try
            {
                List<IeradumuPendingChange> izmainas =
                    await storageService.IegutGaidosasIzmainasAsync();

                izmainas = izmainas
                    .OrderBy(x => x.Izveidots)
                    .ToList();

                foreach (IeradumuPendingChange izmaina in izmainas)
                {
                    await NosutitIzmainuAsync(izmaina);

                    await storageService.NonemtGaidosuIzmainuAsync(
                        izmaina.Id
                    );
                }

                List<IeradumsDataModel> serveraIeradumi =
                    await apiService.IegutVisusAsync();

                await storageService.AizvietotIeradumusAsync(
                    serveraIeradumi
                );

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

        private async Task NosutitIzmainuAsync(
            IeradumuPendingChange izmaina)
        {
            switch (izmaina.Veids)
            {
                case IeradumuIzmainuVeids.Izveidot:
                    await apiService.IzveidotAsync(
                        new IzveidotIeradumsDataModel
                        {
                            Id = izmaina.IeradumsId,
                            LietotajsID = izmaina.LietotajsID,
                            Nosaukums = izmaina.Nosaukums,
                            Apraksts = izmaina.Apraksts,
                            Atkartosana = izmaina.Atkartosana,
                            NedelasDienas =
                                izmaina.NedelasDienas.ToList(),
                            SakumaDatums =
                                izmaina.SakumaDatums ??
                                DateOnly.FromDateTime(DateTime.Today)
                        }
                    );
                    break;

                case IeradumuIzmainuVeids.Labot:
                    await apiService.LabotAsync(
                        izmaina.IeradumsId,
                        new LabotIeradumuDataModel
                        {
                            IeradumsID = izmaina.IeradumsId,
                            Nosaukums = izmaina.Nosaukums,
                            Apraksts = izmaina.Apraksts,
                            Atkartosana = izmaina.Atkartosana,
                            NedelasDienas =
                                izmaina.NedelasDienas.ToList(),
                            SakumaDatums =
                                izmaina.SakumaDatums ??
                                DateOnly.FromDateTime(DateTime.Today)
                        }
                    );
                    break;

                case IeradumuIzmainuVeids.Izpildit:
                    await apiService.AtzimetKaIzpildituAsync(
                        izmaina.IeradumsId,
                        izmaina.IzpildesDatums ??
                        DateOnly.FromDateTime(DateTime.Today)
                    );
                    break;

                case IeradumuIzmainuVeids.Arhivet:
                    await apiService.ArhivetAsync(
                        izmaina.IeradumsId
                    );
                    break;

                case IeradumuIzmainuVeids.Atjaunot:
                    await apiService.AtjaunotNoArhivaAsync(
                        izmaina.IeradumsId
                    );
                    break;
            }
        }
    }
}