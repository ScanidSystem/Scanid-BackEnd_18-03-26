using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;
using System.Reflection.PortableExecutable;

namespace ScanidSystem.Services
{
    public class OtpRepository : IOtpRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;
        public OtpRepository(ISqlConnectionFactory connectionFactory, I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }

        public async Task<UserLoginResult?> VerifyOtpAsync(string email, string otp, string ipAddress, string deviceInfo)
        {
            try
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

                //return new UserLoginResult
                //{
                //    UserId = reader.GetInt64(reader.GetOrdinal("user_id")),
                //    Email = reader.GetString(reader.GetOrdinal("email")),
                //    role_id = reader.GetInt32(reader.GetOrdinal("role_id")),
                //    schoolid= reader.GetInt64(reader.GetOrdinal("school_id")),
                //    section_type_id = reader.GetInt32(reader.GetOrdinal("section_type_id")),
                //};

                return new UserLoginResult
                {
                    UserId = reader.GetInt64("user_id"),
                    Email = reader.GetString("email"),
                    role_id = reader.GetInt32("role_id"),
                    schoolid = reader.IsDBNull("school_id") ? null : reader.GetInt64("school_id"),
                    section_type_id = reader.IsDBNull("section_type_id") ? null : reader.GetInt32("section_type_id")
                };
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                   "AuthController.VerifyOtp/OtpRepository.VerifyOtpAsync",
                   ex.Message,
                   ex.StackTrace ?? "",
                   email,
                   ipAddress
               );
                return new UserLoginResult
                {
                    UserId = null,
                    Email = ex.Message,
                    role_id = null
                }; 
            }
            
        }
    }
}
