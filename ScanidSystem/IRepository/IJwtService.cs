namespace ScanidSystem.IRepository
{
    public interface IJwtService
    {
        string GenerateToken(long userId, string email, string role);
    }
}
