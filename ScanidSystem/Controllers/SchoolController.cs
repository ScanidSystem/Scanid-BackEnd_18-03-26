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
    //[Authorize]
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
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddSchoolWithUser([FromForm] AddSchoolRequest request)
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //if (request.Token == null)
            //    return Unauthorized("UserId claim missing");

            //var userId = long.Parse(userIdClaim.Value);
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

            var userIdStr = "4";//HttpContext.Session.GetString("UserId");
            if (request.SchoolPhoto == null)
            {
                return BadRequest("FILE NOT RECEIVED");
            }
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized("Session expired. Please login again.");

            long createdByUserId = Convert.ToInt64(userIdStr);


            if (request == null)
                return BadRequest("Invalid request");
            // Get client IP safely
            try
            {

                if (request.SchoolPhoto != null)
                {
                    var uploadsFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads",
                        "schools"
                    );
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString() +
                                   Path.GetExtension(request.SchoolPhoto.FileName);

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await request.SchoolPhoto.CopyToAsync(stream);
                    }

                    // ✅ SAVE ONLY RELATIVE PATH IN DB
                    request.SchoolPhotoPath = "/uploads/schools/" + fileName;
                }
                else
                {
                    return BadRequest("FILE NOT RECEIVED");
                }

                string result = await _schoolRepository.AddSchoolWithUserAsync(
                    request,
                    createdByUserId,
                    ipAddress
                );

                return Ok(result);
                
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

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while adding the school"
                });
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

        [HttpPut("update/{schoolId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateSchool(long schoolId, [FromForm] AddSchoolRequest request)
        {
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

            if (request.SchoolPhoto != null)
            {
                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "schools"
                );
                Directory.CreateDirectory(uploadsFolder);

                /* ===== DELETE OLD FILE (IF EXISTS) ===== */
                if (!string.IsNullOrEmpty(request.SchoolPhotoPath))
                {
                    var oldFilePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        request.SchoolPhotoPath.TrimStart('/')
                    );

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                /* ===== SAVE NEW FILE ===== */
                var fileName = Guid.NewGuid() + Path.GetExtension(request.SchoolPhoto.FileName);
                var newFilePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await request.SchoolPhoto.CopyToAsync(stream);
                }

                /* ===== UPDATE DB PATH (RELATIVE) ===== */
                request.SchoolPhotoPath = "/uploads/schools/" + fileName;

            }

            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized("UserId claim missing");

            try
            {
                var result = await _schoolRepository.UpdateSchoolAsync(
                    schoolId,
                    request.SchoolName,
                    request.SchoolAddress,
                    request.ContactNumber,
                    Convert.ToInt64(userIdStr),
                    ipAddress,
                    request.SchoolPhotoPath
                );

                return Ok(result);
                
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
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                string res = await _schoolRepository.DeleteSchoolAsync(SchoolId, Convert.ToInt64(userIdStr), ipAddress);
                //return Ok(res);
                return Ok(new
                {
                    success = true,
                    message = res
                });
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
