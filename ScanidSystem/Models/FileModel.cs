namespace ScanidSystem.Models
{
    public class FileModel
    {
        public int id { get; set; } = 0;
        public long? schoolid { get; set; } = null;
        public long? sectionid { get; set; } = null;
        public DateTime? from { get; set; } = null;
        public DateTime? to { get; set; } = null;
        //public IFormFile? file { get; set; } = null;

    }
}
