using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using ScanidSystem.Services;
using System.Data;

public class RoleService : IRoleService
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly I_errorLogger _errorLogger;
    public RoleService(ISqlConnectionFactory connectionFactory, I_errorLogger errorLogger)
    {
        _connectionFactory = connectionFactory;
        _errorLogger = errorLogger;
    }

    public async Task AddRoleAsync(string roleName, string description, string ipAddress)
    {
        using var con = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("sp_AddRole", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@RoleName", roleName);
        cmd.Parameters.AddWithValue("@Description", description);
        cmd.Parameters.AddWithValue("@IpAddress", ipAddress);

        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteRoleAsync(int roleId, string ipAddress)
    {
        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_DeleteRole", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoleId", roleId);
            cmd.Parameters.AddWithValue("@IpAddress", ipAddress ?? "");

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception)
        {
            //await _errorLogger.LogAsync(
            //    "SchoolRepository.DeleteSchoolAsync",
            //    ex.Message,
            //    ex.StackTrace ?? "",
            //    "",
            //    ipAddress);
            throw;
        }

    }


    public async Task<List<RoleDto>> GetRolesAsync()
    {
        var list = new List<RoleDto>();

        try
        {
            using var con = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("sp_GetRoles", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new RoleDto
                {
                    RoleId = reader.GetInt32(reader.GetOrdinal("role_id")),
                    RoleName = reader.GetString(reader.GetOrdinal("role_name")),
                    Description = reader.IsDBNull(reader.GetOrdinal("description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("description")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
                });
            }
        }
        catch (Exception ex)
        {
            await _errorLogger.LogAsync(
                    "RoleService.GetRolesAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
            new RoleDto
            {
                ErrorMessage= ex.Message
            };
        }


        return list;
    }


    public async Task UpdateRoleAsync(
    int roleId,
    string roleName,
    string description,
    string ipAddress)
    {
        using var con = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("sp_UpdateRole", con);

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@RoleId", roleId);
        cmd.Parameters.AddWithValue("@RoleName", roleName);
        cmd.Parameters.AddWithValue("@Description", description ?? "");
        cmd.Parameters.AddWithValue("@IpAddress", ipAddress ?? "");

        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }



}