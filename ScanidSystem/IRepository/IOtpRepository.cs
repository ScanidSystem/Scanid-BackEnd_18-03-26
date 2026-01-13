using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface IOtpRepository
    {
        Task<UserLoginResult?> VerifyOtpAsync(
        string email,
        string otp,
        string ipAddress,
        string deviceInfo
    );
    }
}
