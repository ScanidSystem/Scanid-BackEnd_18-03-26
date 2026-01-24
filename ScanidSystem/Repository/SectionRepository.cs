using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

public class SectionRepository : ISectionRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly I_errorLogger _errorLogger;

    public SectionRepository(
        ISqlConnectionFactory connectionFactory,
        I_errorLogger errorLogger)
    {
        _connectionFactory = connectionFactory;
        _errorLogger = errorLogger;
    }

    public async Task AddSectionAsync(SectionDto dto)
    {
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_AddSection", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionName", dto.SectionName);
            cmd.Parameters.AddWithValue("@Description", dto.Description);
            cmd.Parameters.AddWithValue("@SectionType", dto.SectionType);
            cmd.Parameters.AddWithValue("@CreatedBy", dto.UserId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.AddSectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }
    }

    public async Task MapSectionToSectionAsync(long SectionId, int sectionId, long userId)
    {
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_MapSectionToSection", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", SectionId);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);
            cmd.Parameters.AddWithValue("@CreatedBy", userId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.MapSectionToSectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }
    }

    public async Task<List<SectionDto>> GetSectionsBySectionAsync(long SectionId)
    {
        var list = new List<SectionDto>();

        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_GetSectionsBySection", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", SectionId);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new SectionDto
                {
                    SectionId = reader.GetInt32(reader.GetOrdinal("section_id")),
                    SectionName = reader.GetString(reader.GetOrdinal("section_name")),
                    SectionType = reader.GetString(reader.GetOrdinal("section_type")),
                    Description = reader.GetString(reader.GetOrdinal("description"))
                });
            }
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.GetSectionsBySectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }

        return list;
    }

    
    public async Task<List<SectionDto>> GetAllSectionsAsync()
    {
        var list = new List<SectionDto>();

        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_GetAllSections", con);

            cmd.CommandType = CommandType.StoredProcedure;
            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new SectionDto
                {
                    SectionId = reader.GetInt32(reader.GetOrdinal("section_id")),
                    SectionName = reader.GetString(reader.GetOrdinal("section_name")),
                    Description = reader.GetString(reader.GetOrdinal("description")),
                    SectionType = reader.GetString(reader.GetOrdinal("section_type")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date"))
                });
            }
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.GetAllSectionsAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }

        return list;
    }

    // 🔹 REMOVE SECTION FROM Section (SOFT DELETE)
    public async Task RemoveSectionFromSectionAsync(
        long SectionId,
        int sectionId,
        long userId)
    {
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_RemoveSectionFromSection", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", SectionId);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);
            cmd.Parameters.AddWithValue("@UpdatedBy", userId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.RemoveSectionFromSectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }
    }

    // 🔹 DEACTIVATE SECTION MASTER
    public async Task DeactivateSectionAsync(int sectionId, long userId)
    {
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_DeactivateSection", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", sectionId);
            cmd.Parameters.AddWithValue("@UpdatedBy", userId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.DeactivateSectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            throw;
        }
    }

    public async Task<List<SectionTypeModel>> GetAllSectionTypeRepo()
    {
        var list = new List<SectionTypeModel>();

        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("GetAllSectionType", con);
            cmd.CommandType = CommandType.StoredProcedure;
            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new SectionTypeModel
                {
                    SectionType_id = reader.GetInt32(reader.GetOrdinal("section_type_id")),
                    Section_name = reader.GetString(reader.GetOrdinal("section_type_name")),
                    Description= reader.GetString(reader.GetOrdinal("description"))
                });
            }

        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                "SectionRepository.DeactivateSectionAsync",
                ex.Message,
                ex.StackTrace ?? "",
                "",
                ""
            );
            //throw;
            list.Add(new SectionTypeModel {
            ErrorMsg = ex.Message
            });
        }
        return list;
    }

    public async Task<string> AddSectionType(
    SectionTypeModel sectionType,
    int userId,
    string ipAddress
)
    {
        string result = string.Empty;
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_AddSectionType", con);

            cmd.CommandType = CommandType.StoredProcedure;

            // 🔹 Parameters
            cmd.Parameters.AddWithValue("@SectionNameType", sectionType.Section_name);
            cmd.Parameters.AddWithValue("@Description", sectionType.Description ?? "");
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

            await con.OpenAsync();
          result= Convert.ToString(await cmd.ExecuteNonQueryAsync());
        }
        catch (SqlException ex)
        {
            // 🔥 SQL error (RAISERROR / THROW from SP)
            await _errorLogger.LogAsync(
             "SectionRepository.AddSectionType",
             ex.Message,
             ex.StackTrace ?? "",
             "",
             ""
         );

            result = ex.Message;
            //throw new ApplicationException(ex.Message);
        }
        catch (Exception ex)
        {
            result= ex.Message;
            // 🔥 Any other runtime error
            throw new ApplicationException("Failed to add section type", ex);
        }
        if(result=="-1")
        {
            result = "Inserted Successfully";
        }
        return result;
    }

    public Task MapSectionToSchoolAsync(long schoolId, int sectionId, long userId)
    {
        throw new NotImplementedException();
    }

    public Task<List<SectionDto>> GetSectionsBySchoolAsync(long schoolId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveSectionFromSchoolAsync(long schoolId, int sectionId, long userId)
    {
        throw new NotImplementedException();
    }

    public async Task<string> DeleteSectionAsync(long SectionId, long deletedByUserId, string ipAddress)
    {
        string res = string.Empty;
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_DeleteSectionType", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionTypeId", SectionId);
            cmd.Parameters.AddWithValue("@UserId", deletedByUserId);
            cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

            await con.OpenAsync();
            res = Convert.ToString(await cmd.ExecuteNonQueryAsync());
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
            "SectionRepository.DeleteSchoolAsync",
            ex.Message,
            ex.StackTrace ?? "",
            Convert.ToString(SectionId),
            ipAddress);
            res = ex.Message;
        }
        if (res == "-1")
        {
            return "SectionId and user deleted successfully";
        }
        return res;
    }

    public async Task<DbResponse> UpdateSectionAsync(
    long sectionTypeId,
    string sectionTypeName,
    string description,
    bool isActive,
    long userId,
    string ipAddress)
    {
        DbResponse response = new DbResponse();

        using var con = _connectionFactory.CreateConnection();
        using (SqlCommand cmd = new SqlCommand("sp_Update_SectionType", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            /* ================= PARAMETERS ================= */
            cmd.Parameters.AddWithValue("@section_type_id", sectionTypeId);
            cmd.Parameters.AddWithValue("@section_type_name", sectionTypeName);
            cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@is_active", isActive);
            cmd.Parameters.AddWithValue("@user_id", userId);
            cmd.Parameters.AddWithValue("@ip_address", ipAddress);

            try
            {
                await con.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        response.Message = reader["message"]?.ToString() ?? "";
                        response.Success = Convert.ToInt32(reader["success"]) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                // fallback error
                response.Success = false;
                response.Message = "Database error while updating section";

                // Optional: log exception here
            }
        }

        return response;
    }

    public async Task<DbResponse> UpdateSectionTypeDataAsync(long sectionTypeId, string sectionTypeName, string description, bool isActive, long userId, string ipAddress)
    {
        DbResponse response = new DbResponse();

        using var con = _connectionFactory.CreateConnection();
        using (SqlCommand cmd = new SqlCommand("sp_Update_SectionType", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            /* ================= PARAMETERS ================= */
            cmd.Parameters.AddWithValue("@section_type_id", sectionTypeId);
            cmd.Parameters.AddWithValue("@section_type_name", sectionTypeName);
            cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@is_active", isActive);
            cmd.Parameters.AddWithValue("@user_id", userId);
            cmd.Parameters.AddWithValue("@ip_address", ipAddress);

            try
            {
                await con.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        response.Message = reader["message"]?.ToString() ?? "";
                        response.Success = Convert.ToInt32(reader["success"]) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                // fallback error
                response.Success = false;
                response.Message = "Database error while updating section";

                // Optional: log exception here
            }
        }

        return response;
    }
}




