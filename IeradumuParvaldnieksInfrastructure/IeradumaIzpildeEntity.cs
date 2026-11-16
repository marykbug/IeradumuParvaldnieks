namespace IeradumuParvaldnieksInfrastructure
{
    public class IeradumaIzpildeEntity
    {
        public Guid Id { get; set; }
        public Guid IeradumsID { get; set; }
        public DateOnly Datums { get; set; }
        public IeradumsEntity Ieradums { get; set; } = null!;
    }
}