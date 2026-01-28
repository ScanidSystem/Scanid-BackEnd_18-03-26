namespace ScanidSystem.Models
{
    public class AddSchoolRequest
    {
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public IFormFile? SchoolPhoto { get; set; }   // 👈 FILE
        public string? SchoolPhotoPath { get; set; }
        //public string? SchoolPhotoPath { get; set; }
        //public string? PersonPhotoPath { get; set; }


    }
}
