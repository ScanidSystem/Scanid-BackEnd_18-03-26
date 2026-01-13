using Microsoft.AspNetCore.Connections;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Crypto.Macs;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using System.Data;

namespace ScanidSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;
        // 🔥 INJECT HERE
        public EmailService(ISqlConnectionFactory connectionFactory, I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }
        public async Task SendOtpAsync(string email, string otp, string addressIP)
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("sp_SendOtp", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 150)
                {
                    Value = email
                });

                command.Parameters.Add(new SqlParameter("@OtpHash", SqlDbType.VarChar, 255)
                {
                    Value = otp
                });

                command.Parameters.Add(new SqlParameter("@IpAddress", SqlDbType.VarChar, 45)
                {
                    Value = addressIP ?? string.Empty
                });

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "AuthController.SendOtp/EmailService.SendOtpAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    email,
                    addressIP
                );
            }
            
        }
    }
}
