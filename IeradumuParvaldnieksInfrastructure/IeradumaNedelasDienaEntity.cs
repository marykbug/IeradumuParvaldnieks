using IeradumuParvaldnieksKlases;
namespace IeradumuParvaldnieksInfrastructure
{
    public class IeradumaNedelasDienaEntity
    {
        public Guid IeradumsID { get; set; }
        public NedelasDienas Diena { get; set; }
        public IeradumsEntity Ieradums { get; set; } = null!;
    }
}