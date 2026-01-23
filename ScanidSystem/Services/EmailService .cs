using Microsoft.AspNetCore.Connections;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Crypto.Macs;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;
using System.Net;
using System.Net.Mail;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace ScanidSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;
        // 🔥 INJECT HERE
        public EmailService(ISqlConnectionFactory connectionFactory, I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }
        public async Task<string> SendOtpAsync(string email, string otp, string addressIP)
        {
            string res= string.Empty;
            try
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("sp_SendOtp", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 150)
                {
                    Value = email
                });

                command.Parameters.Add(new SqlParameter("@OtpHash", SqlDbType.VarChar, 255)
                {
                    Value = otp
                });

                command.Parameters.Add(new SqlParameter("@IpAddress", SqlDbType.VarChar, 45)
                {
                    Value = addressIP ?? string.Empty
                });

                await connection.OpenAsync();
               res= Convert.ToString(await command.ExecuteNonQueryAsync());

                // 5️⃣ Send OTP on Email (PLAIN OTP)
                await SendOtpEmailAsync(email, otp, addressIP??"");
                


            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "AuthController.SendOtp/EmailService.SendOtpAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    email,
                    addressIP
                );
                res= ex.Message;
            }
            return res;
            
        }

        public async Task SendOtpEmailAsync(string email, string otp, string addressIP)
        {
            string res = string.Empty;
            EmailConfig config = null;
            try
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("SELECT Email, port, password, hostname FROM EMAIL_MASTER", connection);
                connection.Open();
                SqlDataReader dr = command.ExecuteReader();

                if (dr.Read())
                {
                    config = new EmailConfig()
                    {
                        Email = dr["Email"].ToString()??"",
                        Port = Convert.ToInt32(dr["port"]),
                        Password = dr["password"].ToString(),
                        HostName = dr["hostname"].ToString()
                    };
                }

                connection.Close();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(config.Email);   // your email
                mail.To.Add(email);
                mail.Subject = "Login Id Created";
                mail.Body = "<div>Hey there, your <span class='il'><span class='il'><span class='il'>OTP</span></span></span> for <b>SCANID DASHBOARD</b> Login is "+ otp + "<div></div><div><br>" +
                "</div></div>";
                mail.IsBodyHtml = true;

                // Change this line:
                // SmtpClient smtp = new SmtpClient(config.HostName, config.Port);

                // To this:
                SmtpClient smtp = new SmtpClient(config.HostName, config.Port ?? 587);
                smtp.Credentials = new NetworkCredential(config.Email, config.Password);
                smtp.EnableSsl = true;

                smtp.Send(mail);
                
            }
            catch (Exception ex)
            {

                await _errorLogger.LogAsync(
                    "AuthController.SendOtp/EmailService.SendOtpEmailAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    email,
                    addressIP
                );
            }
        }
    }
}
