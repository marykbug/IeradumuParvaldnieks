namespace IeradumuParvaldnieksInfrastructure
{
    public class LietotajsEntity
    {
        public Guid Id { get; set; }
        public string Lietotajvards { get; set; } = "";
        public string ParolesHash { get; set; } = "";
        public DateTimeOffset Izveidots { get; set; }
    }
}