using System.Net;
using System.Net.Mail;

namespace ScanidSystem.Email
{
    public class EmailService
    {
        public void SendOtp(string email, string otp)
        {
            MailMessage mail = new();
            mail.To.Add(email);
            mail.Subject = "ERP Login OTP";
            mail.Body = $"Your OTP is {otp}";

            SmtpClient smtp = new("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("email", "app-password");
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
    }
}
