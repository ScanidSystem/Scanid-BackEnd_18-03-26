using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Macs;
using ScanidSystem.DBContext;
using ScanidSystem.Email;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using ScanidSystem.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        //private readonly ApplicationDBContext _context;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly I_errorLogger _errorLogger;
        private readonly IOtpRepository _otpRepository;
        private readonly IJwtService _jwtService;
        // GET: api/<AuthController>

        public AuthController(IOtpService otpService, IEmailService emailService, I_errorLogger err, IOtpRepository otpRepository, IJwtService jwtService)
        {
            _otpService = otpService;
            _emailService = emailService;
            _errorLogger = err;
            _otpRepository = otpRepository;
            _jwtService = jwtService;
        }

        [HttpGet]
        public string Get()
        {
            return "Hello Data";
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(SendOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest("Email is required");

            var otp = _otpService.GenerateOtp();

            // Get client IP safely
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";

            try
            {
                // 4️⃣ Save OTP in DB via Stored Procedure
                await _emailService.SendOtpAsync(
                    request.Email,
                    otp,
                    ipAddress
                );

                // 5️⃣ Send OTP on Email (PLAIN OTP)
                //await _emailService.SendOtpAsync(
                //    request.Email,
                //    otp,
                //    ipAddress
                //);

                return Ok("OTP Sent Successfully");
            }
            catch (Exception ex)
            {
                // OPTIONAL: log error using sp_LogError
                await _errorLogger.LogAsync(
                    "AuthController.SendOtp",
                    ex.Message,
                    ex.StackTrace ?? "",
                    request.Email,
                    ipAddress
                );

                return StatusCode(500, "Unable to send OTP. Please try again.");

            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request)
        {
            string ipAddress =
                   HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                   ?? HttpContext.Connection.RemoteIpAddress?.ToString()
                   ?? "UNKNOWN";
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Otp))
                    return BadRequest("Invalid request");

                //var otpHash = BCrypt.Net.BCrypt.HashPassword(request.Otp);

                

                // 1️⃣ OTP verify via SP (throws error if invalid)
                var user = await _otpRepository.VerifyOtpAsync(
                    request.Email,
                    request.Otp,
                    ipAddress,
                    ""
                );

                // 2️⃣ JWT token generate (🔥 YAHAN BANTA HAI TOKEN)
                var token = _jwtService.GenerateToken(
                    Convert.ToInt64(user.UserId),
                    user.Email ?? "",
                    user.RoleName ?? ""
                );

                // 3️⃣ React ko response bhejo
                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        id = user.UserId,
                        email = user.Email,
                        role = user.RoleName
                    }
                });
            }
            catch (Exception ex)
            {
                // OPTIONAL: log error using sp_LogError
                await _errorLogger.LogAsync(
                    "AuthController.VerifyOtp",
                    ex.Message,
                    ex.StackTrace ?? "",
                    request.Email??"",
                    ipAddress
                );

                return StatusCode(500, "Not found OTP.");
            }
         

           // return Ok("Login Successful");
        }

       
    }
}
