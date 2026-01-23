namespace ScanidSystem.Models
{
    public class AddSchoolRequest
    {
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;

        public string? SchoolPhotoPath { get; set; }
        public string? PersonPhotoPath { get; set; }
        public long? RoleId { get; set; }
        public string Token { get; set; } = string.Empty;
        public long? UserId { get; set; } 

    }
}
