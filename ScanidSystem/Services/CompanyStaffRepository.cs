using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

namespace ScanidSystem.Services
{
    public class CompanyStaffRepository : ICompanyStaffRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;

        public CompanyStaffRepository(
            ISqlConnectionFactory connectionFactory,
            I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }
        public async Task<string> AddCompanyStaffAsync(
        AddCompanyStaffRequest request,
        long createdByUserId,
        string ipAddress)
        {
            string res= string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_AddCompanyStaff", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffName", request.StaffName);
                cmd.Parameters.AddWithValue("@StaffEmail", request.StaffEmail);
                cmd.Parameters.AddWithValue("@StaffAddress", request.StaffAddress ?? "");
                cmd.Parameters.AddWithValue("@ContactNumber", request.ContactNumber ?? "");
                cmd.Parameters.AddWithValue("@JoiningDate", request.JoiningDate);
                cmd.Parameters.AddWithValue("@Designation", request.Designation ?? "");
                cmd.Parameters.AddWithValue("@RoleId", request.RoleId);
                cmd.Parameters.AddWithValue("@CreatedByUserId", createdByUserId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

                await con.OpenAsync();
               res= Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffRepository.AddCompanyStaffAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    request.StaffEmail,
                    ipAddress
                );
                res=ex.Message;
            }
            return res;
        }

        public async Task<string> DeleteCompanyStaffAsync(
        long staffId,
        long deletedByUserId,
        string ipAddress)
        {
            string res= string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteCompanyStaff", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffId", staffId);
                cmd.Parameters.AddWithValue("@DeletedByUserId", deletedByUserId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

                await con.OpenAsync();
               res= Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffRepository.DeleteCompanyStaffAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ipAddress
                );
                res=ex.Message;
            }
            return res;
        }


        public async Task<List<CompanyStaffDto>> GetCompanyStaffAsync()
        {
            var list = new List<CompanyStaffDto>();

            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetCompanyStaff", con);

                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new CompanyStaffDto
                    {
                        StaffId = reader.GetInt64("staff_id"),
                        StaffName = reader.GetString("staff_name"),
                        StaffEmail = reader.GetString("staff_email"),
                        ContactNumber = reader.GetString("contact_number"),
                        Designation = reader.GetString("designation"),
                        JoiningDate = reader.GetDateTime("joining_date"),
                        IsActive = reader.GetBoolean("is_active")
                    });
                }
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffRepository.GetCompanyStaffAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                list.Add(new CompanyStaffDto
                {
                    ErrorMessage = ex.Message
                });
            }

            return list;
        }

        public async Task<string> UpdateCompanyStaffAsync(
        long staffId,
        UpdateCompanyStaffRequest request,
        long updatedByUserId,
        string ipAddress)
        {
            string res= string.Empty;
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_UpdateCompanyStaff", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffId", staffId);
                cmd.Parameters.AddWithValue("@StaffName", request.StaffName);
                cmd.Parameters.AddWithValue("@StaffAddress", request.StaffAddress ?? "");
                cmd.Parameters.AddWithValue("@ContactNumber", request.ContactNumber ?? "");
                cmd.Parameters.AddWithValue("@Designation", request.Designation ?? "");
                cmd.Parameters.AddWithValue("@UpdatedByUserId", updatedByUserId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

                await con.OpenAsync();
                res=Convert.ToString(await cmd.ExecuteNonQueryAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffRepository.UpdateCompanyStaffAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ipAddress
                );
                res=ex.Message;
            }
            return res;
        }

    }
}
