namespace ScanidSystem.Models
{
    public class RemoveSectionRequest
    {
        public long SchoolId { get; set; }
        public int SectionId { get; set; }
        public long UserId { get; set; }
    }
}
