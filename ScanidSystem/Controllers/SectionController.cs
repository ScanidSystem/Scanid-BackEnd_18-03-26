using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionController : ControllerBase
    {
        // GET: api/<SectionController>
        private readonly ISectionService _service;
        private readonly I_errorLogger _errorLogger;

        public SectionController(ISectionService service, I_errorLogger errorLogger)
        {
            _service = service;
            _errorLogger = errorLogger;
        }


        //private long GetUserId()
        //{
        //    return Convert.ToInt64(
        //        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        //    );
        //}

        // 🔹 GET ALL SECTIONS (MASTER)
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _service.GetAllSectionsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.GetAll",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to fetch sections");
            }
        }

        // 🔹 REMOVE SECTION FROM SCHOOL
        //[HttpDelete("school")]
        //public async Task<IActionResult> RemoveFromSchool(
        //    [FromBody] RemoveSectionRequest request)
        //{
        //    try
        //    {
        //        await _service.RemoveSectionFromSchoolAsync(
        //            request.SchoolId,
        //            request.SectionId,
        //            GetUserId()
        //        );

        //        return Ok(new { message = "Section removed from school" });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogger.LogAsync(
        //            "SectionController.RemoveFromSchool",
        //            ex.Message,
        //            ex.StackTrace ?? "",
        //            "",
        //            HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
        //        );
        //        return StatusCode(500, "Failed to remove section");
        //    }
        //}

        //// 🔹 DEACTIVATE SECTION MASTER
        //[HttpPut("deactivate/{sectionId}")]
        //public async Task<IActionResult> Deactivate(int sectionId, long UserId)
        //{
        //    try
        //    {
        //        await _service.DeactivateSectionAsync(sectionId, UserId);
        //        return Ok(new { message = "Section deactivated" });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogger.LogAsync(
        //            "SectionController.Deactivate",
        //            ex.Message,
        //            ex.StackTrace ?? "",
        //            "",
        //            HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
        //        );
        //        return StatusCode(500, "Failed to deactivate section");
        //    }
        //}

            // 🔹 ADD SECTION MASTER
            [HttpPost("add")]
        public async Task<IActionResult> AddSection([FromBody] SectionDto dto)
        {
            try
            {
                await _service.AddSectionAsync(dto);
                return Ok(new { message = "Section added successfully" });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.AddSection",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to add section");
            }
        }

        // 🔹 MAP SECTION TO SCHOOL
        [HttpPost("map")]
        public async Task<IActionResult> MapSection([FromBody] MapSectionRequest req)
        {
            try
            {
                await _service.MapSectionToSchoolAsync(
                    req.SchoolId,
                    req.SectionId,
                    req.UserId
                );
                return Ok(new { message = "Section mapped to school" });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.MapSection",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Mapping failed");
            }
        }

        // 🔹 GET SECTIONS BY SCHOOL
        [HttpGet("school/{schoolId}")]
        public async Task<IActionResult> GetBySchool(long schoolId)
        {
            try
            {
                var data = await _service.GetSectionsBySchoolAsync(schoolId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.GetBySchool",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to fetch sections");
            }
        }

        // 🔹 REMOVE SECTION FROM SCHOOL
        [HttpDelete("school")]
        public async Task<IActionResult> RemoveFromSchool(
            [FromBody] RemoveSectionRequest request)
        {
            try
            {
                await _service.RemoveSectionFromSchoolAsync(
                    request.SchoolId,
                    request.SectionId,
                    request.UserId
                );

                return Ok(new { message = "Section removed from school" });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.RemoveFromSchool",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to remove section");
            }
        }
        // 🔹 DEACTIVATE SECTION MASTER
        [HttpPut("deactivate/{sectionId}")]
        public async Task<IActionResult> Deactivate(int sectionId,long UserId)
        {
            try
            {
                await _service.DeactivateSectionAsync(sectionId, UserId);
                return Ok(new { message = "Section deactivated" });
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.Deactivate",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to deactivate section");
            }
        }
    }
}
