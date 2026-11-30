namespace IeradumuParvaldnieksMAUI.Models
{
    public enum IeradumuIzmainuVeids
    {
        Izveidot,
        Labot,
        Izpildit,
        Arhivet,
        Atjaunot
    }
    public class IeradumuPendingChange
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid IeradumsId { get; set; }
        public IeradumuIzmainuVeids Veids { get; set; }
        public DateTimeOffset Izveidots { get; set; } = DateTimeOffset.UtcNow;
        public string LietotajsID { get; set; } = "";
        public string Nosaukums { get; set; } = "";
        public string Apraksts { get; set; } = "";
        public string Atkartosana { get; set; } = "";
        public List<string> NedelasDienas { get; set; } = new();
        public DateOnly? SakumaDatums { get; set; }
        public DateOnly? IzpildesDatums { get; set; }
    }
}
