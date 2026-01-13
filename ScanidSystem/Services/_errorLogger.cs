using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using System.Data;

namespace ScanidSystem.Services
{
    public class _errorLogger : I_errorLogger
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public _errorLogger(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task LogAsync(
        string source,
        string message,
        string stackTrace,
        string email,
        string ipAddress)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_LogError", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Source", SqlDbType.VarChar, 100)
                {
                    Value = source
                });

                cmd.Parameters.Add(new SqlParameter("@Message", SqlDbType.VarChar)
                {
                    Value = message
                });

                cmd.Parameters.Add(new SqlParameter("@StackTrace", SqlDbType.VarChar)
                {
                    Value = stackTrace ?? string.Empty
                });

                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 150)
                {
                    Value = email ?? string.Empty
                });

                cmd.Parameters.Add(new SqlParameter("@IpAddress", SqlDbType.VarChar, 45)
                {
                    Value = ipAddress ?? string.Empty
                });

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch
            {
                // ⚠️ VERY IMPORTANT:
                // Logger kabhi exception throw nahi karega
                // Warna infinite loop / app crash ho sakta hai

                // Optional: write to file / console
                // Console.WriteLine("Error while logging error");
            }
        }
    }
}
