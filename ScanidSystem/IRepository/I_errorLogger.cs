using System.Diagnostics;

namespace ScanidSystem.IRepository
{
    public interface I_errorLogger
    {
        Task LogAsync(
        string source,
        string message,
        string stackTrace,
        string email,
        string ipAddress
        );
    }
}
