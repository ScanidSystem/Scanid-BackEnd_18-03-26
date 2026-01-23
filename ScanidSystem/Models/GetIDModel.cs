namespace ScanidSystem.Models
{
    public class GetIDModel
    {
        public long id { get; set; }
        public int userId { get; set; }
        public string? email { get; set; } = string.Empty;
        public string? role { get; set; } = string.Empty;
        public string? token { get; set; }
    }
}
