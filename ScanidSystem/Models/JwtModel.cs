namespace ScanidSystem.Models
{
    public class JwtModel
    {
        public long userId { get; set; }
        public string? email { get; set; } = string.Empty;
        public long? role { get; set; }
        public string? token { get; set; }
    }
}
