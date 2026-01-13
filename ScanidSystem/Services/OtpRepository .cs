using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

namespace ScanidSystem.Services
{
    public class OtpRepository : IOtpRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public OtpRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<UserLoginResult?> VerifyOtpAsync(string email, string otp, string ipAddress, string deviceInfo)
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_VerifyOtp", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@OtpHash", otp);
            cmd.Parameters.AddWithValue("@IpAddress", ipAddress ?? "");
            cmd.Parameters.AddWithValue("@DeviceInfo", deviceInfo ?? "");

            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            if (!reader.Read())
                return null;

            return new UserLoginResult
            {
                UserId = reader.GetInt64(reader.GetOrdinal("user_id")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                RoleName = reader.GetString(reader.GetOrdinal("role_name"))
            };
        }
    }
}
