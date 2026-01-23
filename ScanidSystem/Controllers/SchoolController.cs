using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using ScanidSystem.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolRepository _schoolRepository;
        private readonly I_errorLogger _errorLogger;

        public SchoolController(ISchoolRepository schoolRepository, I_errorLogger errorLogger)
        {
            _schoolRepository = schoolRepository;
            _errorLogger = errorLogger;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddSchoolWithUser([FromBody] AddSchoolRequest request)
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //if (request.Token == null)
            //    return Unauthorized("UserId claim missing");

            //var userId = long.Parse(userIdClaim.Value);

            if (request == null)
                return BadRequest("Invalid request");
            // Get client IP safely
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                // For demonstration, using a fixed user ID. Replace with actual authenticated user ID.
                //long createdByUserId = 1;

               string res= await _schoolRepository.AddSchoolWithUserAsync(request, (long)request.UserId, ipAddress);
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SchoolController.AddSchoolWithUser",
                    ex.Message,
                    ex.StackTrace ?? "",
                    request.Email,
                    ipAddress
                );
                return StatusCode(500, "An error occurred while adding the school and user");
            }
        }
        
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetSchoolDashboard()
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //var userId = long.Parse(userIdClaim.Value);

            try
            {
                var dashboardData = await _schoolRepository.GetSchoolDashboardAsync();

                return Ok(dashboardData);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SchoolController.GetSchoolDashboard",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN"
                );
                return StatusCode(500, "An error occurred while retrieving the school dashboard data");
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSchool(long schoolId, [FromBody] AddSchoolRequest request)
        {
            //if (request.Token == null)
            //    return Unauthorized("UserId claim missing");

            //if (request == null)
            //    return BadRequest("Invalid request");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                if (request.UserId == null)
                    return Unauthorized("UserId claim missing");

                string res = await _schoolRepository.UpdateSchoolAsync(
                      schoolId,
                     request.SchoolName,
                     request.SchoolAddress,
                     request.ContactNumber,
                     request.UserId.Value,
                     ipAddress
                 );
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SchoolController.UpdateSchool",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    ipAddress
                );
                return StatusCode(500, "An error occurred while updating the school");
            }
        }

        [HttpDelete("delete/{SchoolId}")]
        public async Task<IActionResult> DeleteSchool(long SchoolId)
        {
            // Use getidM directly as required by the repository signature
            // long schoolId = getidM.id;

            //if (getidM.userId == null)
            //    return Unauthorized("UserId claim missing");

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                string res = await _schoolRepository.DeleteSchoolAsync(SchoolId, 4, "::1");
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SchoolController.DeleteSchool",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    ipAddress
                );
                return StatusCode(500, "An error occurred while deleting the school");
            }
        }
    }
}
