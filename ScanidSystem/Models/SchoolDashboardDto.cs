namespace ScanidSystem.Models
{
    public class SchoolDashboardDto
    {
        public long SchoolId { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string SchoolPhotoPath { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public string PersonPhotoPath { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public string ErrorMsg { get; set; } = string.Empty;
        
    }
}
