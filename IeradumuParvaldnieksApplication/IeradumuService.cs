using IeradumuParvaldnieksKlases;
using System;
using System.Collections.Generic;
using System.Text;
namespace IeradumuParvaldnieksApplication
{
    public class IeradumuService
    {
        private readonly IIeradumuRepository repository;
        public IeradumuService(IIeradumuRepository repository)
        {
            this.repository = repository;
        }
        // Iegūst visus ieradumus.
        public async Task<List<Ieradums>> IegutVisusAsync()
        {
            return await repository.IegutVisusAsync();
        }
        // Iegūst vienu ieradumu pēc identifikatora.
        public async Task<Ieradums> IegutPecIdAsync(Guid id)
        {
            Ieradums? ieradums = await repository.IegutPecIdAsync(id);
            if (ieradums == null)
            {
                throw new KeyNotFoundException(
                    "Ieradums nav atrasts."
                );
            }
            return ieradums;
        }
        // Izveido jaunu ieradumu.
        public async Task<Ieradums> IzveidotAsync(
            string lietotajsID,
            string nosaukums,
            string apraksts,
            IeradumuAtkartosana atkartosana,
            IEnumerable<NedelasDienas> nedelasDienas,
            DateOnly sakumaDatums,
            Guid? id = null)
        {
            if (id.HasValue && id.Value != Guid.Empty)
            {
                Ieradums? esosais =
                    await repository.IegutPecIdAsync(id.Value);

                if (esosais != null)
                {
                    if (!esosais.LietotajsID.Equals(
                            lietotajsID,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Ieraduma ID jau tiek izmantots."
                        );
                    }

                    return esosais;
                }
            }
            Guid jaunaisId = id.HasValue && id.Value != Guid.Empty
                ? id.Value
                : Guid.NewGuid();
            Ieradums ieradums;
            if (atkartosana == IeradumuAtkartosana.Nedela)
            {
                ieradums = new Ieradums(jaunaisId, nosaukums, lietotajsID, apraksts, atkartosana, nedelasDienas, sakumaDatums);
            }
            else
            {
                ieradums = new Ieradums(jaunaisId, nosaukums, lietotajsID, apraksts, atkartosana, sakumaDatums);
            }
            await repository.PievienotAsync(ieradums);
            return ieradums;
        }
        // Labo esošu ieradumu.
        public async Task LabotAsync(
            Guid id,
            string nosaukums,
            string apraksts,
            IeradumuAtkartosana atkartosana,
            IEnumerable<NedelasDienas> nedelasDienas,
            DateOnly sakumaDatums)
        {
            Ieradums ieradums =
                await IegutPecIdAsync(id);
            ieradums.Labot(
                nosaukums,
                apraksts,
                atkartosana,
                nedelasDienas,
                sakumaDatums
            );
            await repository.SaglabatAsync(ieradums);
        }
        // Arhivē ieradumu.
        public async Task ArhivetAsync(Guid id)
        {
            Ieradums ieradums = await IegutPecIdAsync(id);
            ieradums.Arhivet();
            await repository.SaglabatAsync(ieradums);
        }
        // Atzīmē ieradumu kā izpildītu konkrētajā datumā.
        public async Task AtzimetKaIzpildituAsync(
            Guid id,
            DateOnly datums)
        {
            Ieradums ieradums = await IegutPecIdAsync(id);

            if (ieradums.Izpildes.Any(x => x.Datums == datums))
            {
                return;
            }

            ieradums.AtzimetKaIzpilditu(datums);
            await repository.SaglabatAsync(ieradums);
        }
        // Iegūst ieraduma izpildes ierakstus.
        public async Task<IReadOnlyList<IeradumaIzpilde>>
            IegutIzpildesAsync(Guid id)
        {
            Ieradums ieradums = await IegutPecIdAsync(id);
            return ieradums.Izpildes;
        }
        public async Task AtjaunotNoArhivaAsync(Guid id)
        {
            Ieradums ieradums = await IegutPecIdAsync(id);

            if (ieradums.Status == IeradumuStatus.Aktivs)
            {
                return;
            }

            ieradums.AtjaunotNoArhiva();
            await repository.SaglabatAsync(ieradums);
        }
    }
}
