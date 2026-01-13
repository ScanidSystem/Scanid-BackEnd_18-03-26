namespace ScanidSystem.Configurations
{
    public class OtpSettings
    {
        public int OtpLength { get; set; }
        public int ExpiryMinutes { get; set; }
        public int MaxRetry { get; set; }
    }
}
