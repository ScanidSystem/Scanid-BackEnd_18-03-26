namespace ScanidSystem.Models
{
    public class FileInfoModel
    {
        public IFormFile? file { get; set; } = null;
        public string? Message { get; set; } = null;
        public long? schoolId { get; set; }
        public long? SectionId { get; set; }
        public string? reason { get; set; }
        public string? file_path_fileupload { get; set; }
    }
}
