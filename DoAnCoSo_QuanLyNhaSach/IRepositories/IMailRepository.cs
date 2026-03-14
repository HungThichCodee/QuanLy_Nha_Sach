using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IMailRepository
    {
        Task<bool> SendMail(MailData mailData);
    }
}
