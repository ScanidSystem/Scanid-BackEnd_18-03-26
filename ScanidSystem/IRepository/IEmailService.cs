namespace ScanidSystem.IRepository
{
    public interface IEmailService
    {
        Task<string> SendOtpAsync(string email, string otp, string addressIP);
        
    }
}
