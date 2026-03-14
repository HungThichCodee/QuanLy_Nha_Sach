using System.Net.Mail;
using System.Net;

namespace ViewQLNS.Repositories
{
    public class EFEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message, string pttt, string tongtien)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true, //bật bảo mật
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("dungtrantrung603@gmail.com", "iichpnaggithrkvt")
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("dungtrantrung603@gmail.com"),
                Subject = subject,
                Body = $"{message}\nPayment Method: {pttt}\nTotal Amount: {tongtien}",
                IsBodyHtml = false
            };

            mailMessage.To.Add(email);

            return client.SendMailAsync(mailMessage);
        }
    }
}