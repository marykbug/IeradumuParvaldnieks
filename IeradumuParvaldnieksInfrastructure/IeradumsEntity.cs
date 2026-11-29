using IeradumuParvaldnieksKlases;
namespace IeradumuParvaldnieksInfrastructure
{
    public class IeradumsEntity
    {
        public Guid Id { get; set; }
        public string LietotajsID { get; set; } = "";
        public string Nosaukums { get; set; } = "";
        public string Apraksts { get; set; } = "";
        public IeradumuStatus Status { get; set; }
        public IeradumuAtkartosana Atkartosana { get; set; }
        public DateOnly SakumaDatums { get; set; }
        public DateTimeOffset Izveidots { get; set; }
        public DateTimeOffset Labots { get; set; }
        public List<IeradumaIzpildeEntity> Izpildes { get; set; } = new();
        public List<IeradumaNedelasDienaEntity> NedelasDienas { get; set; } = new();
    }
}