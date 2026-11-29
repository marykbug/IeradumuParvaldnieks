using System;
using System.Collections.Generic;
/// Bazēts uz "UzdevumuParvaldnieksKlases/Uzdevums"
namespace IeradumuParvaldnieksKlases
{
    public class Ieradums
    {
        private Guid ID;
        public Guid Id
        {
            get { return ID; }
        }
        private string nosaukums;
        public string Nosaukums
        {
            get { return nosaukums; }
        }
        private string apraksts;
        public string Apraksts
        {
            get { return apraksts; }
        }
        private string lietotajsid;
        public string LietotajsID
        {
            get { return lietotajsid; }
        }
        private IeradumuStatus status;
        public IeradumuStatus Status
        {
            get { return status; }
        }
        private List<IeradumaIzpilde> izpildes =
            new List<IeradumaIzpilde>();
        public IReadOnlyList<IeradumaIzpilde> Izpildes
        {
            get { return izpildes.AsReadOnly(); }
        }
        private IeradumuAtkartosana atkartosana;
        public IeradumuAtkartosana Atkartosana
        {
            get { return atkartosana; }
        }
        private List<NedelasDienas> nedelasDienas =
            new List<NedelasDienas>();
        public IReadOnlyList<NedelasDienas> NedelasDienas
        {
            get { return nedelasDienas.AsReadOnly(); }
        }
        private DateOnly sakumaDatums;
        public DateOnly SakumaDatums
        {
            get { return sakumaDatums; }
        }
        public DateTimeOffset Izveidots { get; }
        private DateTimeOffset labots;
        public DateTimeOffset Labots
        {
            get { return labots; }
        }
        // Vecais konstruktors.
        // Ja sākuma datums nav norādīts, izmanto šodienu.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart)
            : this(
                id,
                nos,
                lietid,
                apr,
                atkart,
                DateOnly.FromDateTime(DateTime.Today))
        {
        }
        // Izmanto ieradumiem, kuriem nav jānorāda nedēļas dienas.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart,
            DateOnly sakumaDatums)
        {
            if (atkart == IeradumuAtkartosana.Nedela)
            {
                throw new ArgumentException(
                    "Nedēļas ieradumam jānorāda nedēļas dienas."
                );
            }
            ParbauditPamatdatus(
                id,
                nos,
                lietid
            );
            ID = id;
            nosaukums = nos;
            apraksts = apr;
            lietotajsid = lietid;
            status = IeradumuStatus.Aktivs;
            atkartosana = atkart;
            this.sakumaDatums = sakumaDatums;
            Izveidots = DateTimeOffset.UtcNow;
            labots = Izveidots;
        }
        // Vecais nedēļas ieraduma konstruktors.
        // Ja sākuma datums nav norādīts, izmanto šodienu.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart,
            IEnumerable<NedelasDienas> dienas)
            : this(
                id,
                nos,
                lietid,
                apr,
                atkart,
                dienas,
                DateOnly.FromDateTime(DateTime.Today))
        {
        }
        // Izmanto nedēļas ieradumam ar izvēlētām nedēļas dienām.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart,
            IEnumerable<NedelasDienas> dienas,
            DateOnly sakumaDatums)
        {
            ParbauditPamatdatus(
                id,
                nos,
                lietid
            );
            List<NedelasDienas> izveletasDienas =
                new List<NedelasDienas>(dienas);

            if (atkart == IeradumuAtkartosana.Nedela &&
                izveletasDienas.Count == 0)
            {
                throw new ArgumentException(
                    "Nedēļas ieradumam jāizvēlas vismaz viena nedēļas diena."
                );
            }
            ID = id;
            nosaukums = nos;
            apraksts = apr;
            lietotajsid = lietid;
            status = IeradumuStatus.Aktivs;
            atkartosana = atkart;
            this.sakumaDatums = sakumaDatums;
            if (atkartosana ==
                IeradumuAtkartosana.Nedela)
            {
                nedelasDienas =
                    izveletasDienas;
            }
            Izveidots = DateTimeOffset.UtcNow;
            labots = Izveidots;
        }
        // Vecais konstruktors saglabāta ieraduma atjaunošanai.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart,
            IEnumerable<NedelasDienas> dienas,
            IeradumuStatus saglabataisStatus,
            DateTimeOffset izveidots,
            DateTimeOffset labots,
            IEnumerable<DateOnly> izpildesDatumi)
            : this(
                id,
                nos,
                lietid,
                apr,
                atkart,
                dienas,
                DateOnly.FromDateTime(
                    izveidots.Date))
        {
            // Atjauno saglabāto izpildes vēsturi bez
            // pašreizējā grafika pārbaudes.
            foreach (DateOnly datums
                     in izpildesDatumi)
            {
                IeradumaIzpilde izpilde =
                    new IeradumaIzpilde(
                        this,
                        datums
                    );

                izpildes.Add(izpilde);
            }
            status = saglabataisStatus;
            Izveidots = izveidots;
            this.labots = labots;
        }
        // Izmanto saglabāta ieraduma atjaunošanai ar sākuma datumu.
        public Ieradums(
            Guid id,
            string nos,
            string lietid,
            string apr,
            IeradumuAtkartosana atkart,
            IEnumerable<NedelasDienas> dienas,
            DateOnly sakumaDatums,
            IeradumuStatus saglabataisStatus,
            DateTimeOffset izveidots,
            DateTimeOffset labots,
            IEnumerable<DateOnly> izpildesDatumi)
            : this(
                id,
                nos,
                lietid,
                apr,
                atkart,
                dienas,
                sakumaDatums)
        {
            // Atjauno saglabāto izpildes vēsturi bez
            // pašreizējā grafika pārbaudes.
            foreach (DateOnly datums
                     in izpildesDatumi)
            {
                IeradumaIzpilde izpilde =
                    new IeradumaIzpilde(
                        this,
                        datums
                    );
                izpildes.Add(izpilde);
            }
            status = saglabataisStatus;
            Izveidots = izveidots;
            this.labots = labots;
        }
        private void ParbauditPamatdatus(
            Guid id,
            string nos,
            string lietid)
        {
            if (string.IsNullOrWhiteSpace(lietid))
            {
                throw new ArgumentException(
                    "Lietotāja ID nedrīkst būt tukšs."
                );
            }
            if (string.IsNullOrWhiteSpace(nos) ||
                nos.Length > 100)
            {
                throw new ArgumentException(
                    "Ieraduma nosaukumam jābūt no 1 līdz 100 rakstzīmēm."
                );
            }
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Ieraduma ID nedrīkst būt tukšs."
                );
            }
        }
        public void Arhivet()
        {
            status = IeradumuStatus.Arhivets;
            labots = DateTimeOffset.UtcNow;
        }
        public void AtjaunotNoArhiva()
        {
            if (status == IeradumuStatus.Aktivs)
            {
                throw new InvalidOperationException(
                    "Ieradums nav arhivēts."
                );
            }

            status = IeradumuStatus.Aktivs;
            labots = DateTimeOffset.UtcNow;
        }
        public void Labot(
            string jaunNos,
            string jaunApr)
        {
            Labot(
                jaunNos,
                jaunApr,
                atkartosana,
                nedelasDienas,
                sakumaDatums
            );
        }
        public void Labot(
            string jaunNos,
            string jaunApr,
            IeradumuAtkartosana jaunAtkart)
        {
            List<NedelasDienas> dienas =
                new List<NedelasDienas>();

            if (jaunAtkart ==
                IeradumuAtkartosana.Nedela)
            {
                dienas =
                    new List<NedelasDienas>(
                        nedelasDienas
                    );
            }
            Labot(
                jaunNos,
                jaunApr,
                jaunAtkart,
                dienas,
                sakumaDatums
            );
        }
        public void Labot(
            string jaunNos,
            string jaunApr,
            IeradumuAtkartosana jaunAtkart,
            IEnumerable<NedelasDienas> jaunasDienas)
        {
            Labot(
                jaunNos,
                jaunApr,
                jaunAtkart,
                jaunasDienas,
                sakumaDatums
            );
        }
        // Ļauj mainīt arī ieraduma sākuma datumu.
        public void Labot(
            string jaunNos,
            string jaunApr,
            IeradumuAtkartosana jaunAtkart,
            IEnumerable<NedelasDienas> jaunasDienas,
            DateOnly jaunSakumaDatums)
        {
            if (string.IsNullOrWhiteSpace(jaunNos) ||
                jaunNos.Length > 100)
            {
                throw new ArgumentException(
                    "Ieraduma nosaukumam jābūt no 1 līdz 100 rakstzīmēm."
                );
            }
            if (string.IsNullOrWhiteSpace(jaunApr))
            {
                throw new ArgumentException(
                    "Ieraduma apraksts nedrīkst būt tukšs."
                );
            }
            List<NedelasDienas> izveletasDienas =
                new List<NedelasDienas>(
                    jaunasDienas
                );
            if (jaunAtkart ==
                    IeradumuAtkartosana.Nedela &&
                izveletasDienas.Count == 0)
            {
                throw new ArgumentException(
                    "Nedēļas ieradumam jāizvēlas vismaz viena nedēļas diena."
                );
            }
            nosaukums = jaunNos;
            apraksts = jaunApr;
            atkartosana = jaunAtkart;
            sakumaDatums = jaunSakumaDatums;
            if (atkartosana ==
                IeradumuAtkartosana.Nedela)
            {
                nedelasDienas =
                    izveletasDienas;
            }
            else
            {
                nedelasDienas =
                    new List<NedelasDienas>();
            }
            labots = DateTimeOffset.UtcNow;
        }
        // Pārbauda, vai norādītajā datumā ieradums ir jāizpilda.
        public bool IrIzpildesDiena(
            DateOnly datums)
        {
            if (datums < sakumaDatums)
            {
                return false;
            }
            if (atkartosana ==
                IeradumuAtkartosana.Diena)
            {
                return true;
            }
            if (atkartosana ==
                IeradumuAtkartosana.Nedela)
            {
                NedelasDienas diena =
                    ParveidotNedelasDienu(
                        datums.DayOfWeek
                    );

                return nedelasDienas.Contains(
                    diena
                );
            }
            if (atkartosana ==
                IeradumuAtkartosana.Menesis)
            {
                int izpildesDiena =
                    Math.Min(
                        sakumaDatums.Day,
                        DateTime.DaysInMonth(
                            datums.Year,
                            datums.Month
                        )
                    );
                return datums.Day ==
                    izpildesDiena;
            }
            if (atkartosana ==
                IeradumuAtkartosana.Gads)
            {
                if (datums.Month !=
                    sakumaDatums.Month)
                {
                    return false;
                }
                int izpildesDiena =
                    Math.Min(
                        sakumaDatums.Day,
                        DateTime.DaysInMonth(
                            datums.Year,
                            sakumaDatums.Month
                        )
                    );
                return datums.Day ==
                    izpildesDiena;
            }
            return false;
        }
        private NedelasDienas ParveidotNedelasDienu(
            DayOfWeek diena)
        {
            switch (diena)
            {
                case DayOfWeek.Monday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Pirmdiena;
                case DayOfWeek.Tuesday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Otrdiena;
                case DayOfWeek.Wednesday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Tresdiena;
                case DayOfWeek.Thursday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Ceturtdiena;
                case DayOfWeek.Friday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Piektdiena;
                case DayOfWeek.Saturday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Sestdiena;
                case DayOfWeek.Sunday:
                    return IeradumuParvaldnieksKlases
                        .NedelasDienas.Svetdiena;
                default:
                    throw new ArgumentException(
                        "Nederīga nedēļas diena."
                    );
            }
        }
        // Atzīmē jaunu izpildi tikai tad,
        // ja ieradums šajā datumā ir ieplānots.
        public void AtzimetKaIzpilditu(
            DateOnly datums)
        {
            if (status ==
                IeradumuStatus.Arhivets)
            {
                throw new InvalidOperationException(
                    "Arhivētu ieradumu nevar atzīmēt kā izpildītu."
                );
            }
            if (!IrIzpildesDiena(datums))
            {
                throw new InvalidOperationException(
                    "Šajā datumā ieradums nav jāizpilda."
                );
            }
            foreach (IeradumaIzpilde izpilde
                     in izpildes)
            {
                if (izpilde.Datums == datums)
                {
                    throw new InvalidOperationException(
                        "Ieradums šajā datumā jau ir izpildīts."
                    );
                }
            }
            IeradumaIzpilde jaunaIzpilde =
                new IeradumaIzpilde(
                    this,
                    datums
                );
            izpildes.Add(jaunaIzpilde);
        }
        public bool IrIzpilditsSodien()
        {
            DateOnly sodien =
                DateOnly.FromDateTime(
                    DateTime.Today
                );
            foreach (IeradumaIzpilde izpilde
                     in izpildes)
            {
                if (izpilde.Datums == sodien)
                {
                    return true;
                }
            }
            return false;
        }
        public string IzpilditsSodien
        {
            get
            {
                if (IrIzpilditsSodien())
                {
                    return "Jā";
                }
                return "Nē";
            }
        }
    }
}