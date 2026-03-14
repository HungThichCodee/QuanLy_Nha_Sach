

using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IGioHangRepository
    {
        public bool Add(Guid IdKhachHang, DateTime ngaytao);
        public bool Update(Guid Id, DateTime ngaytao);
        public bool Delete(Guid Id);
        public GioHang GetById(Guid Id);
        public List<GioHang> GetAll();
        GioHangViewModel GetCart(List<GioHangRequest> request);
        GioHangViewModel GetCartLogin(string idNguoiDung);
        Task<bool> DeleteCartbyIDCTSP (Guid idctsp, Guid idNguoiDung);
        Task<bool> UpdateCart(Guid idctsp, int soluong, Guid idNguoiDung);
        Task<bool> DeleteCart(Guid idNguoiDung);

        Task<bool> DeleteCartAsync(Guid idNguoiDung);
        Task<bool> AddCart(ChiTietGioHang chiTietGioHang);
    }
}
