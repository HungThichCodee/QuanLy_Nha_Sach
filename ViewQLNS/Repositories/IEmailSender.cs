namespace ViewQLNS.Repositories
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message, string pttt, string tongtien);

    }
}