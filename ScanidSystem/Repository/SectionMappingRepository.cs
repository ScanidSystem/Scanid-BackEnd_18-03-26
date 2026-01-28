using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;
using static System.Collections.Specialized.BitVector32;

namespace ScanidSystem.Repository
{
    public class SectionMappingRepository : ISectionMappingRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;

        public SectionMappingRepository(ISqlConnectionFactory sqlConnectionFactory,I_errorLogger i_ErrorLogger)
        {
            _connectionFactory = sqlConnectionFactory;
            _errorLogger = i_ErrorLogger;
        }
        public async Task<DbResponse> AddSectionMapping(
       SectionModel sectionModel, FilePathModel md,
       long userId,
       string ipAddress)
        {
            var response = new DbResponse();
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_AddSection", con);

                cmd.CommandType = CommandType.StoredProcedure;

                // 🔹 INPUT PARAMETERS
                cmd.Parameters.AddWithValue("@SectionName", "");
                cmd.Parameters.AddWithValue("@Description", (object?)sectionModel.description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SectionType", "");
                cmd.Parameters.AddWithValue("@SectionTypeId", (object?)sectionModel.Section_type_id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SchoolId", (object?)sectionModel.schoolId ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@SchoolLogoPath", (object?)md.School_Logo_Path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LanyardPath", (object?)md.Lanyard_Path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IdCardPath", (object?)md.Id_Card_Path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SignaturePath", (object?)md.Signature_Path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MarksheetPath", (object?)md.Marksheet_Path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReportPath", (object?)md.Report_Path ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@user_id", userId);
                cmd.Parameters.AddWithValue("@CreatedBy", userId);
                cmd.Parameters.AddWithValue("@ipAddress", ipAddress ?? (object)DBNull.Value);

                await con.OpenAsync();

                // 🔹 READ RESPONSE FROM SP
                using var reader = await cmd.ExecuteReaderAsync();

                if (reader.Read())
                {
                    response.Success = true;
                    response.Message = reader["message"]?.ToString() ?? "Section added successfully";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Section insertion failed";
                }
            }
            catch (SqlException sqlEx)
            {
                response.Success = false;
                response.Message = sqlEx.Message;

                // 🔥 LOG SQL ERROR
                await _errorLogger.LogAsync(
                    "Repository.AddSectionMapping",
                    sqlEx.Message,
                    sqlEx.StackTrace ?? "",
                    userId.ToString(),
                    ipAddress
                );
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Unexpected error occurred";

                // 🔥 LOG GENERAL ERROR
                await _errorLogger.LogAsync(
                    "Repository.AddSectionMapping",
                    ex.Message,
                    ex.StackTrace ?? "",
                    userId.ToString(),
                    ipAddress
                );
            }

            return response;
        }

        public async Task<List<SectionViewModel>> GetSectionDashboardAsync()
        {
            var list = new List<SectionViewModel>();
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("GetAllSectionData", con);

                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new SectionViewModel
                    {
                        Section_Id = reader.GetInt32("section_id"),
                        School_Name = reader.GetString("school_name"),
                        Contact_Number = reader.GetString("contact_number"),
                        Section_Type_Name = reader.GetString("section_type_name"),
                        Description = reader.GetString("description")
                        

                    });
                }
            }
            catch (Exception ex)
            {

                await _errorLogger.LogAsync(
                "SectionMappingRepository.GetSectionDashboardAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                "");
                throw;
            }
            return list;
        }

        public async Task<DbResponse> DeleteSectionMapping(
       long SectionId, long userId,
       string ipAddress)
        {
            var response = new DbResponse();
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteSection", con);

                cmd.CommandType = CommandType.StoredProcedure;

                // 🔹 INPUT PARAMETERS
                
                cmd.Parameters.AddWithValue("@SectionId", SectionId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@IpAddress", ipAddress ?? (object)DBNull.Value);

                await con.OpenAsync();

                // 🔹 READ RESPONSE FROM SP
                using var reader = await cmd.ExecuteReaderAsync();

                if (reader.Read())
                {
                    response.Success = true;
                    response.Message = reader["message"]?.ToString() ?? "Section deleted successfully";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Section insertion failed";
                }
            }
            catch (SqlException sqlEx)
            {
                response.Success = false;
                response.Message = sqlEx.Message;

                // 🔥 LOG SQL ERROR
                await _errorLogger.LogAsync(
                    "SectionMappingRepository.AddSectionMapping",
                    sqlEx.Message,
                    sqlEx.StackTrace ?? "",
                    userId.ToString(),
                    ipAddress
                );
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Unexpected error occurred";

                // 🔥 LOG GENERAL ERROR
                await _errorLogger.LogAsync(
                    "SectionMappingRepository.AddSectionMapping",
                    ex.Message,
                    ex.StackTrace ?? "",
                    userId.ToString(),
                    ipAddress
                );
            }

            return response;
        }

    }
}
