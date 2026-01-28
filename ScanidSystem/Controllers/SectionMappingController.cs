using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionMappingController : ControllerBase
    {
        private readonly I_errorLogger _errorLogger;
        private readonly ISectionMappingService _IsectionService;
        
        public SectionMappingController(I_errorLogger errorLogger, ISectionMappingService IsectionService)
        {
            _errorLogger = errorLogger;
            _IsectionService = IsectionService;
        }

        // GET: api/<SectionMappingController>

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetSchoolDashboard()
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //var userId = long.Parse(userIdClaim.Value);
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");

            try
            {
                var dashboardData = await _IsectionService.GetSectionDashboardAsyncService();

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

        [HttpPost("add-section-mapping")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddSectionMapping([FromForm] SectionModel request)
        {
            FilePathModel md = new FilePathModel();
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

            try
            {
                if (request.School_logo != null)
                    md.School_Logo_Path = await SaveFileAsync(request.School_logo, "School_logo");

                if (request.Id_Card != null)
                    md.Id_Card_Path = await SaveFileAsync(request.Id_Card, "Id_Card");

                if (request.lanyard != null)
                    md.Lanyard_Path = await SaveFileAsync(request.lanyard, "lanyard");

                if (request.Signature != null)
                    md.Signature_Path = await SaveFileAsync(request.Signature, "Signature");

                if (request.Marksheet != null)
                    md.Marksheet_Path = await SaveFileAsync(request.Marksheet, "Marksheet");

                if (request.Report != null)
                    md.Report_Path = await SaveFileAsync(request.Report, "Report");

                var result = await _IsectionService.AddSectionMappingService(request,md, Convert.ToInt64(userIdStr), ipAddress);
                return Ok(new
                {
                    success = result.Success,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionMapping.AddSectionMapping",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return Ok(new
                {
                    success = false,
                    message = "An error occurred while adding the section mapping"
                });
                //throw;
            }
        }

        private async Task<string?> SaveFileAsync(IFormFile file, string folderName)
        {
            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                folderName
            );

            Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{folderName}/{fileName}";
        }

        [HttpDelete("delete/{sectionId}")]
        public async Task<IActionResult> DeleteSectionMapping(long sectionId)
        {
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                var result = await _IsectionService.DeleteSectionMappingService(sectionId, Convert.ToInt64(userIdStr), ipAddress);
                return Ok(new
                {
                    success = result.Success,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionMapping.DeleteSectionMapping",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return Ok(new
                {
                    success = false,
                    message = "An error occurred while deleting the section mapping"
                });
            }

        }
        }
}
