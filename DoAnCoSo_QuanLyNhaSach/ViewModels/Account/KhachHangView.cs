using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.Account
{
    public class KhachHangView
    {
        [Key]
        public Guid IDKhachHang { get; set; }
        [Required(ErrorMessage = "mời bạn nhập tên")]
        [StringLength(70, ErrorMessage = "Tên không được quá 70 kí tự")]
        public string Ten { get; set; }

        [Required(ErrorMessage = "mời bạn nhập mật khẩu")]
        public string Password { get; set; }

        public int? GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }
        [EmailAddress]

        public string Email { get; set; }

        public string? DiaChi { get; set; }

        public string? SDT { get; set; }
        public int? DiemTich { get; set; }
        public int? TrangThai { get; set; }
    }
}
