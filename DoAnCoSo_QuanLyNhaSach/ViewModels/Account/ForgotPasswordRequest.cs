using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.Account
{
    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress]
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
