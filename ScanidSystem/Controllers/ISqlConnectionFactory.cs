using Microsoft.Data.SqlClient;

namespace ScanidSystem.Controllers
{
    public interface ISqlConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
