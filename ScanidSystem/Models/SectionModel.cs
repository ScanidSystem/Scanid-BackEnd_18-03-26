namespace ScanidSystem.Models
{
    public class SectionModel
    {
        public int? Section_Id { get; set; } = 0;

        public int? Section_type_id { get; set; }

        public string? description { get; set; }
        public long? schoolId { get; set; }

        public IFormFile? School_logo { get; set; }
        //public string? School_Logo_Path { get; set; }
        public IFormFile? lanyard { get; set; }
        //public string? Lanyard_Path { get; set; }

        public IFormFile? Id_Card { get; set; }
        //public string? Id_Card_Path { get; set; }
        public IFormFile? Signature { get; set; }

        //public string? Signature_Path { get; set; }
        public IFormFile? Marksheet { get; set; }

        //public string? Marksheet_Path { get; set; }
        public IFormFile? Report { get; set; }
        //public string? Report_Path { get; set; }
    }
}
