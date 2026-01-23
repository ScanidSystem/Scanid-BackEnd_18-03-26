using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScanidSystem.Models;
using ScanidSystem.Services;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {

        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("UserId claim missing");

            var userId = long.Parse(userIdClaim.Value);

            var roles = await _roleService.GetRolesAsync();
            return Ok(roles);
        }
        catch
        {
            return StatusCode(500, "Unable to fetch roles");
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddRole([FromBody] RoleDto request)
    {

        if (string.IsNullOrWhiteSpace(request.RoleName))
            return BadRequest("Role name is required");

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("UserId claim missing");

            var userId = long.Parse(userIdClaim.Value);

            await _roleService.AddRoleAsync(
                request.RoleName,
                request.Description ?? "",
                ip
            );

            return Ok(new { message = "Role added successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{roleId}")]
    public async Task<IActionResult> UpdateRole(int roleId, [FromBody] RoleDto request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized("UserId claim missing");

        var userId = long.Parse(userIdClaim.Value);

        try
        {
            await _roleService.UpdateRoleAsync(
                roleId,
                request.RoleName,
                request.Description ?? "",
                ip
            );

            return Ok(new { message = "Role updated successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{roleId}")]
    public async Task<IActionResult> DeleteRole(int roleId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized("UserId claim missing");

        var userId = long.Parse(userIdClaim.Value);

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

        try
        {
            await _roleService.DeleteRoleAsync(roleId, ip);
            return Ok(new { message = "Role deleted successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
