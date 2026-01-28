using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;
using System;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        // GET: api/<FileUploadController>
        private readonly IFileUploadService fileUploadService;
        private readonly I_errorLogger _errorLogger;

        public FileUploadController(IFileUploadService _fileUploadService, I_errorLogger errorLogger)
        {
            fileUploadService = _fileUploadService;
            _errorLogger = errorLogger;
        }

        [HttpGet("GetData")]
        public async Task<ActionResult> GetData(DateTime from, DateTime to)
        {
            string From = from.ToString("yyyy-MM-dd");
            string To = to.ToString("yyyy-MM-dd");

            var userIdStr = HttpContext.Session.GetString("UserId") ?? "4";
            var schoolid = HttpContext.Session.GetString("schoolid") ?? "";


            var res = await fileUploadService.GetAllData("SELECT_ADMIN",0,From,To,Convert.ToInt64(userIdStr));


            return Ok(/*result*/);
        }

        [HttpPost("UploadFiles")]
        public async Task<ActionResult> UploadFiles(FileModel model)
        {

           string FromDate = model.from?.ToString("yyyy-MM-dd")??"";
           string ToDate = model.to?.ToString("yyyy-MM-dd") ?? "";
           var userIdStr = HttpContext.Session.GetString("UserId")??"4";

            var result = await fileUploadService.GetFilesAsyncService(
                model.schoolid??0,
                model.sectionid ?? 0,
                1,
                model.from,
                model.to,
                userIdStr);
            
            await fileUploadService.GetFileByIdAsyncService(model.id);

            return Ok(result);
        }

        [HttpPost("SaveFileInfo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> SaveFileInfo([FromForm] FileInfoModel model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId")??"04";
            string fileName = "";
            string Email= HttpContext.Session.GetString("Email") ?? "Unknown";

            try
            {
                if (model.file != null)
                {
                    var uploadsFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads",
                        "UploadFiles"
                    );
                    Directory.CreateDirectory(uploadsFolder);

                     fileName = Guid.NewGuid().ToString() +
                                   Path.GetExtension(model.file.FileName);

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.file.CopyToAsync(stream);
                    }

                    // ✅ SAVE ONLY RELATIVE PATH IN DB
                    model.file_path_fileupload = "/uploads/schools/" + fileName;
                }
                else
                {
                    return BadRequest("FILE NOT RECEIVED");
                }

                await fileUploadService.SaveFileInfoToDatabase(
                model,
                "UPLOAD_ADMIN",
                fileName,
                userIdStr,
                Email);
                return Ok("File info saved successfully.");
            }
            catch (Exception ex)
            {

                throw;
            }
            

           
        }
    }
}
