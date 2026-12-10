namespace IeradumuParvaldnieksDataModels
{
    public class AutentifikacijasAtbildeDataModel
    {
        public string Token { get; set; } = "";
        public Guid LietotajsId { get; set; }
        public string Lietotajvards { get; set; } = "";
        public DateTimeOffset DerigsLidz { get; set; }
    }
}
