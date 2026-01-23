using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyStaffController : ControllerBase
    {
        private readonly ICompanyStaffRepository _repository;
        private readonly I_errorLogger _errorLogger;

        public CompanyStaffController(ICompanyStaffRepository repository, I_errorLogger errorLogger)
        {
            _repository = repository;
            _errorLogger = errorLogger;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add(AddCompanyStaffRequest request)
        {
            string res = string.Empty;
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //var userId = long.Parse(userIdClaim.Value);
            //if (request == null)
            //    return BadRequest("Invalid request");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                res=await _repository.AddCompanyStaffAsync(request, 1, ipAddress);
                
                return Ok(res);
            }
            catch (Exception ex)
            {

                await _errorLogger.LogAsync(
                    "CompanyStaffController.Add",
                    ex.Message,
                    ex.StackTrace ?? "",
                    request.StaffEmail,
                    ipAddress
                );
                return StatusCode(500, "An error occurred while adding the school and user");

            }
        }

        [HttpPut("update/{staffId}")]
        public async Task<IActionResult> Update(long staffId, UpdateCompanyStaffRequest request)
        {
            string res = string.Empty;
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //var userId = long.Parse(userIdClaim.Value);
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

            try
            {
                res=await _repository.UpdateCompanyStaffAsync(staffId, request, 1, ip);
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffController.UpdateSchool",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    ip
                );
                return StatusCode(500, "An error occurred while updating the school");
                //throw;
            }
        }

        [HttpDelete("delete/{staffId}")]
        public async Task<IActionResult> Delete(long staffId)
        {
            string res = string.Empty;
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //var userId = long.Parse(userIdClaim.Value);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
              res=await _repository.DeleteCompanyStaffAsync(staffId, 1, ip);
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "CompanyStaffController.Delete",
                    ex.Message,
                    ex.StackTrace ?? "",
                    Convert.ToString(staffId),
                    ip
                );
                return StatusCode(500, "An error occurred while adding the school and user");


            }

        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            string res= string.Empty;
            try
            {
                var dashboard = await _repository.GetCompanyStaffAsync();
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                   "CompanyStaffController.List",
                   ex.Message,
                   ex.StackTrace ?? "",
                   "",
                   ""
               );
                return StatusCode(500, "An error occurred while adding the school and user");

            }

        }
    }
}
