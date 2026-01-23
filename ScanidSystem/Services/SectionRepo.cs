using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

namespace ScanidSystem.Services
{
    public class SectionRepo : ISectionRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;
        public SectionRepo(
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

        public async Task<List<SectionDto>> GetSectionsBySchoolAsync(long schoolId)
        {
            var list = new List<SectionDto>();

            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetSectionsBySchool", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);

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
                    "SectionRepository.GetSectionsBySchoolAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ""
                );
                throw;
            }

            return list;
        }

        public async Task MapSectionToSchoolAsync(long schoolId, int sectionId, long userId)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_MapSectionToSchool", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.Parameters.AddWithValue("@SectionId", sectionId);
                cmd.Parameters.AddWithValue("@CreatedBy", userId);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionRepository.MapSectionToSchoolAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ""
                );
                throw;
            }
        }

        public async Task RemoveSectionFromSchoolAsync(long schoolId, int sectionId, long userId)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_RemoveSectionFromSchool", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.Parameters.AddWithValue("@SectionId", sectionId);
                cmd.Parameters.AddWithValue("@UpdatedBy", userId);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionRepository.RemoveSectionFromSchoolAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    ""
                );
                throw;
            }
        }
    }
}
