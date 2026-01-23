namespace ScanidSystem.Models
{
    public class SectionDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SectionType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UserId { get; set; }

    }
}
