using ScanidSystem.IRepository;

namespace ScanidSystem.Services
{
    public class _errorLogger : I_errorLogger
    {
        public async Task LogAsync(string source, string message, string stackTrace, string email, string ipAddress)
        {
            throw new NotImplementedException();
        }
    }
}
