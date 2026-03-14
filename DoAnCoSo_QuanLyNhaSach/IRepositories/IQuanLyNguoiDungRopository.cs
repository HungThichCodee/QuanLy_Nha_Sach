using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IQuanLyNguoiDungRopository
    {
        Task<LoginViewModel> Login(string lg, string password);
        Task<KhachHang> RegisterKhachHang(KhachHangViewModel khachHang);
        Task<NhanVien> RegisterNhanVien(NhanVienViewModel nhanVien);
        Task<bool> ChangePassword(string email, string password, string newPassword);
        Task<bool> ChangePassword(ChangePasswordRequest request);
        Task<bool> ForgetPassword(string email);
        Task<LoginViewModel> UpdateProfile(LoginViewModel loginViewModel);
        Task<bool> ResetPassword(ResetPasswordRequest model);
        public Task<int> UseDiemTich(int diem, string id);
        //Nhinh thêm
        Task<bool> AddNhanhKH(KhachHang kh);
    }
}
