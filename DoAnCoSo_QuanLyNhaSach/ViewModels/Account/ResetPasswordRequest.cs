using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.Account
{
    public class ResetPasswordRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; }
        public string ResetToken { get; set; }
        [Required]
        public string Password { get; set; }
        [Required, Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
