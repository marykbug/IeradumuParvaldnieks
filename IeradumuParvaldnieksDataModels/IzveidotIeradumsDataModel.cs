using System;
using System.Collections.Generic;
using System.Text;

namespace IeradumuParvaldnieksDataModels
{
    public class IzveidotIeradumsDataModel
    {
        public Guid Id { get; set; }
        public string LietotajsID { get; set; } = "";
        public string Nosaukums { get; set; } = "";
        public string Apraksts { get; set; } = "";
        public string Atkartosana { get; set; } = "";
        public List<string> NedelasDienas { get; set; } = new();
        public DateOnly SakumaDatums { get; set; } =
            DateOnly.FromDateTime(DateTime.Today);
    }
}
