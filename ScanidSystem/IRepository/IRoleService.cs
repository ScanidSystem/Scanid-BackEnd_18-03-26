using ScanidSystem.Models;

public interface IRoleService
{
    Task AddRoleAsync(string roleName, string description, string ipAddress);
    Task UpdateRoleAsync(int roleId, string roleName, string description, string ipAddress);
    Task DeleteRoleAsync(int roleId, string ipAddress);
    Task<List<RoleDto>> GetRolesAsync();
}
