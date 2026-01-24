using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;
using ScanidSystem.Services;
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

        // 🔹 REMOVE SECTION FROM Section
        //[HttpDelete("Section")]
        //public async Task<IActionResult> RemoveFromSection(
        //    [FromBody] RemoveSectionRequest request)
        //{
        //    try
        //    {
        //        await _service.RemoveSectionFromSectionAsync(
        //            request.SectionId,
        //            request.SectionId,
        //            GetUserId()
        //        );

        //        return Ok(new { message = "Section removed from Section" });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogger.LogAsync(
        //            "SectionController.RemoveFromSection",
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

        // 🔹 MAP SECTION TO Section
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
        public async Task<IActionResult> Deactivate(int sectionId, long UserId)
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

        [HttpGet("SectionTypeAll")]
        public async Task<IActionResult> GetAllSectionTypes()
        {
            try
            {
                var data = await _service.GetAllSectionType();
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.GetAllSectionTypes",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to fetch section types");
            }
        }

        [HttpPost("AddSectionType")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddSectionType([FromForm] SectionTypeModel sectionType)
        {
            try
            {
                var userIdStr = "4";//HttpContext.Session.GetString("UserId");
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

                if (string.IsNullOrEmpty(userIdStr))
                    return Unauthorized("UserId claim missing");

                string result = await _service.AddSectionTypeService(sectionType, Convert.ToInt32(userIdStr), ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.AddSectionType",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? ""
                );
                return StatusCode(500, "Failed to add section type");
            }
        }

        [HttpDelete("delete/{sectiontype_id}")]
        public async Task<IActionResult> DeleteSection(long sectiontype_id)
        {
            // Use getidM directly as required by the repository signature
            // long SectionId = getidM.id;

            //if (getidM.userId == null)
            //    return Unauthorized("UserId claim missing");
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            try
            {
                string res = await _service.DeleteSectionAsync(sectiontype_id, Convert.ToInt64(userIdStr), ipAddress);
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
                    "SectionController.DeleteSection",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    ipAddress
                );
                return StatusCode(500, "An error occurred while deleting the Section");
            }
        }

        [HttpPut("update/{sectionType_id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateSectionTypeData(long sectionType_id, [FromForm] SectionTypeModel request)
        {
            var userIdStr = "4";//HttpContext.Session.GetString("UserId");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized("UserId claim missing");
            try
            {
                var result = await _service.UpdateSectionAsyncService(
                    sectionType_id,
                    request.Section_name,
                    request.Description,
                    true,
                    Convert.ToInt64(userIdStr),
                    ipAddress
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "SectionController.UpdateSectionTypeData",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "N/A",
                    ipAddress
                );
                return StatusCode(500, "An error occurred while updating the section type");
            }
        }
    }
}
