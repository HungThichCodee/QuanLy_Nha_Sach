using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;
using Microsoft.AspNetCore.Mvc;

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailController : ControllerBase
    {
        private readonly IMailRepository _iMailRepository;
        public MailController(IMailRepository mailRepository) 
        {
            _iMailRepository = mailRepository;
        }
        [HttpPost("SendMail")]
        public bool SendMail(MailData mailData)
        {
            return _iMailRepository.SendMail(mailData).Result;
        }
    }
}
