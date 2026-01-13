using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ScanidSystem.Controllers;
namespace ScanidSystem.Services
{
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ERPDB")
                ?? throw new InvalidOperationException(
                    "Connection string 'ERPDB' not found in appsettings.json");
        }
        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
