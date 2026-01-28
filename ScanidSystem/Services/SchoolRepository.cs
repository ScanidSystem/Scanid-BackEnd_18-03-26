using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ScanidSystem.Services
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;
        public SchoolRepository(ISqlConnectionFactory connectionFactory, I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }

        public async Task<string> AddSchoolWithUserAsync(AddSchoolRequest request, long createdByUserId, string ipAddress)
        {
            string res=string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_AddSchoolWithUser", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SchoolName", request.SchoolName);
                cmd.Parameters.AddWithValue("@SchoolAddress", request.SchoolAddress);
                cmd.Parameters.AddWithValue("@ContactNumber", request.ContactNumber);
                cmd.Parameters.AddWithValue("@SchoolPhotoPath",request.SchoolPhotoPath ?? "");

                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@PersonName", request.PersonName);
                cmd.Parameters.AddWithValue("@PersonPhotoPath", "D//"/*request.PersonPhotoPath ?? ""*/);
                cmd.Parameters.AddWithValue("@RoleId", 2);

                cmd.Parameters.AddWithValue("@CreatedByUserId", createdByUserId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

                await con.OpenAsync();
                res=Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                "SchoolRepository.AddSchoolWithUserAsync",
                ex.Message,
                ex.StackTrace ?? "",
                request.Email,
                ipAddress
            );

                res = ex.Message;
                
            }
            if(res=="-1")
            {
                return "School and user added successfully";
            }

            return res;
        }

        public async Task<string> DeleteSchoolAsync(long SchoolId, long deletedByUserId, string ipAddress)
        {
            string res = string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteSchool", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                cmd.Parameters.AddWithValue("@DeletedByUserId", 4);
                cmd.Parameters.AddWithValue("@IpAddress", "::1");

                await con.OpenAsync();
                res=Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                "SchoolRepository.DeleteSchoolAsync",
                ex.Message,
                ex.StackTrace ?? "",
                Convert.ToString(SchoolId),
                ipAddress);
                res= ex.Message;
            }
            if (res == "3")
            {
                return "School and user deleted successfully";
            }
            return res;
        }

        public async Task<List<SchoolDashboardDto>> GetSchoolDashboardAsync()
        {
            var list = new List<SchoolDashboardDto>();
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetSchoolDashboard", con);

                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new SchoolDashboardDto
                    {
                        SchoolId = reader.GetInt64("school_id"),
                        SchoolName = reader.GetString("school_name"),
                        SchoolAddress = reader.GetString("school_address"),
                        ContactNumber = reader.GetString("contact_number"),
                        SchoolPhotoPath = reader.GetString("school_photo_path"),
                        Email = reader.GetString("email"),
                        PersonName = reader.GetString("person_name"),
                        PersonPhotoPath = reader.GetString("person_photo_path"),
                        CreatedAt = reader.GetDateTime("created_at")
                        
                    });
                }
            }
            catch (Exception ex)
            {

                await _errorLogger.LogAsync(
                "SchoolRepository.GetSchoolDashboardAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                "");
                list.Add(new SchoolDashboardDto
                {
                    ErrorMsg = ex.Message
                });
            }
            return list;
        }

        public async Task<string> UpdateSchoolAsync(long SchoolId, string schoolName, string address, string contact, long updatedByUserId, string ipAddress,string schoolPhotoPath)
        {
            string res=string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_UpdateSchool", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                cmd.Parameters.AddWithValue("@SchoolName", schoolName);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@Contact", contact);
                cmd.Parameters.AddWithValue("@UpdatedByUserId", updatedByUserId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress);
                cmd.Parameters.AddWithValue("@school_logo_path", schoolPhotoPath);

                await con.OpenAsync();
               res=Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SchoolRepository.UpdateSchoolAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ipAddress
                );
                res = ex.Message;
            }
            if (res == "2")
            {
                return "School and user Updted successfully";
            }
            return res;
        }
    }
}
