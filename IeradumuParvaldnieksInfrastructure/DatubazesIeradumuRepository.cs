using IeradumuParvaldnieksApplication;
using IeradumuParvaldnieksKlases;
using Microsoft.EntityFrameworkCore;
namespace IeradumuParvaldnieksInfrastructure
{
    public class DatubazesIeradumuRepository : IIeradumuRepository
    {
        private readonly IeradumuDbContext dbContext;
        public DatubazesIeradumuRepository(
            IeradumuDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<List<Ieradums>> IegutVisusAsync()
        {
            List<IeradumsEntity> ieraksti =
                await dbContext.Ieradumi
                    .AsNoTracking()
                    .Include(i => i.Izpildes)
                    .Include(i => i.NedelasDienas)
                    .ToListAsync();
            List<Ieradums> ieradumi = new();
            foreach (IeradumsEntity ieraksts in ieraksti)
            {
                ieradumi.Add(
                    ParveidotParIeradumu(ieraksts)
                );
            }
            return ieradumi;
        }
        public async Task<Ieradums?> IegutPecIdAsync(Guid id)
        {
            IeradumsEntity? ieraksts =
                await dbContext.Ieradumi
                    .AsNoTracking()
                    .Include(i => i.Izpildes)
                    .Include(i => i.NedelasDienas)
                    .FirstOrDefaultAsync(i => i.Id == id);
            if (ieraksts == null)
            {
                return null;
            }
            return ParveidotParIeradumu(ieraksts);
        }
        public async Task PievienotAsync(Ieradums ieradums)
        {
            IeradumsEntity ieraksts =
                ParveidotParEntity(ieradums);
            dbContext.Ieradumi.Add(ieraksts);
            await dbContext.SaveChangesAsync();
        }
        public async Task SaglabatAsync(Ieradums ieradums)
        {
            IeradumsEntity? ieraksts =
                await dbContext.Ieradumi
                    .Include(i => i.Izpildes)
                    .Include(i => i.NedelasDienas)
                    .FirstOrDefaultAsync(
                        i => i.Id == ieradums.Id
                    );
            if (ieraksts == null)
            {
                throw new KeyNotFoundException(
                    "Ieradums nav atrasts."
                );
            }
            // Atjauno ieraduma pamatdatus.
            ieraksts.LietotajsID = ieradums.LietotajsID;
            ieraksts.Nosaukums = ieradums.Nosaukums;
            ieraksts.Apraksts = ieradums.Apraksts;
            ieraksts.Status = ieradums.Status;
            ieraksts.Atkartosana = ieradums.Atkartosana;
            ieraksts.SakumaDatums = ieradums.SakumaDatums;
            ieraksts.Labots = ieradums.Labots;
            // Sinhronizē nedēļas dienas.
            List<NedelasDienas> jaunakasDienas =
                ieradums.NedelasDienas.ToList();

            List<IeradumaNedelasDienaEntity> dzesamasDienas =
                ieraksts.NedelasDienas
                    .Where(d =>
                        !jaunakasDienas.Contains(d.Diena))
                    .ToList();

            dbContext.IeradumaNedelasDienas
                .RemoveRange(dzesamasDienas);
            foreach (NedelasDienas diena in jaunakasDienas)
            {
                bool jauEksiste =
                    ieraksts.NedelasDienas
                        .Any(d => d.Diena == diena);
                if (!jauEksiste)
                {
                    dbContext.IeradumaNedelasDienas.Add(
                        new IeradumaNedelasDienaEntity
                        {
                            IeradumsID = ieradums.Id,
                            Diena = diena
                        }
                    );
                }
            }
            // Pievieno tikai jaunus izpildes ierakstus.
            foreach (IeradumaIzpilde izpilde
                     in ieradums.Izpildes)
            {
                bool jauEksiste =
                    ieraksts.Izpildes.Any(
                        i => i.Datums == izpilde.Datums
                    );
                if (!jauEksiste)
                {
                    dbContext.IeradumaIzpildes.Add(
                        new IeradumaIzpildeEntity
                        {
                            Id = Guid.NewGuid(),
                            IeradumsID = ieradums.Id,
                            Datums = izpilde.Datums
                        }
                    );
                }
            }
            await dbContext.SaveChangesAsync();
        }
        private static Ieradums
            ParveidotParIeradumu(
                IeradumsEntity ieraksts)
        {
            List<NedelasDienas> nedelasDienas =
                ieraksts.NedelasDienas
                    .Select(n => n.Diena)
                    .ToList();
            List<DateOnly> izpildesDatumi =
                ieraksts.Izpildes
                    .Select(i => i.Datums)
                    .ToList();
            return new Ieradums(
                ieraksts.Id,
                ieraksts.Nosaukums,
                ieraksts.LietotajsID,
                ieraksts.Apraksts,
                ieraksts.Atkartosana,
                nedelasDienas,
                ieraksts.SakumaDatums,
                ieraksts.Status,
                ieraksts.Izveidots,
                ieraksts.Labots,
                izpildesDatumi
            );
        }
        private static IeradumsEntity
            ParveidotParEntity(
                Ieradums ieradums)
        {
            IeradumsEntity ieraksts =
                new IeradumsEntity
                {
                    Id = ieradums.Id,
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
            foreach (NedelasDienas diena
                     in ieradums.NedelasDienas)
            {
                ieraksts.NedelasDienas.Add(
                    new IeradumaNedelasDienaEntity
                    {
                        IeradumsID =
                            ieradums.Id,
                        Diena = diena
                    }
                );
            }
            foreach (IeradumaIzpilde izpilde
                     in ieradums.Izpildes)
            {
                ieraksts.Izpildes.Add(
                    new IeradumaIzpildeEntity
                    {
                        Id = Guid.NewGuid(),
                        IeradumsID =
                            ieradums.Id,
                        Datums =
                            izpilde.Datums
                    }
                );
            }
            return ieraksts;
        }
        private static void
            AtjaunotNedelasDienas(
                IeradumsEntity ieraksts,
                Ieradums ieradums)
        {
            List<NedelasDienas> izveletasDienas =
                ieradums.NedelasDienas.ToList();
            List<IeradumaNedelasDienaEntity>
                dzesamasDienas =
                    ieraksts.NedelasDienas
                        .Where(n =>
                            !izveletasDienas.Contains(
                                n.Diena
                            ))
                        .ToList();
            foreach (
                IeradumaNedelasDienaEntity diena
                in dzesamasDienas)
            {
                ieraksts.NedelasDienas.Remove(
                    diena
                );
            }
            foreach (NedelasDienas diena
                     in izveletasDienas)
            {
                bool jauEksiste =
                    ieraksts.NedelasDienas
                        .Any(n =>
                            n.Diena == diena);
                if (!jauEksiste)
                {
                    ieraksts.NedelasDienas.Add(
                        new IeradumaNedelasDienaEntity
                        {
                            IeradumsID =
                                ieradums.Id,
                            Diena = diena
                        }
                    );
                }
            }
        }
        private static void AtjaunotIzpildes(
            IeradumsEntity ieraksts,
            Ieradums ieradums)
        {
            List<DateOnly> izpildesDatumi =
                ieradums.Izpildes
                    .Select(i => i.Datums)
                    .ToList();
            foreach (DateOnly datums
                     in izpildesDatumi)
            {
                bool jauEksiste =
                    ieraksts.Izpildes
                        .Any(i =>
                            i.Datums == datums);
                if (!jauEksiste)
                {
                    ieraksts.Izpildes.Add(
                        new IeradumaIzpildeEntity
                        {
                            Id = Guid.NewGuid(),
                            IeradumsID =
                                ieradums.Id,
                            Datums = datums
                        }
                    );
                }
            }
        }
    }
}