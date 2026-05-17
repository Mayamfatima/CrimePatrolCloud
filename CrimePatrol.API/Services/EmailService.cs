using System.Net;
using System.Net.Mail;

namespace CrimePatrol.API.Services
{
    public class EmailService
    {
        public async Task SendOTPEmail(
            string toEmail,
            string otp)
        {
            MailMessage message =
                new MailMessage();

            message.From =
                new MailAddress(
                    "mayaamfatima.5488@gmail.com");

            message.To.Add(toEmail);

            message.Subject =
                "Crime Patrol OTP Verification";

            message.Body =
                $"Your OTP Code Is: {otp}";

            SmtpClient smtp =
                new SmtpClient("smtp.gmail.com");

            smtp.Port = 587;

            smtp.Credentials =
                new NetworkCredential(
                    "mayaamfatima.5488@gmail.com",
                    "umng islq dplu vtla");

            smtp.EnableSsl = true;

            await smtp.SendMailAsync(message);
        }
    }
}