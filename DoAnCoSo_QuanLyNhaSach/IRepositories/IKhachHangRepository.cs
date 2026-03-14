using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IKhachHangRepository
    {
        Task<KhachHang> Add(KhachHangViewModel nv);
        public KhachHang GetById(Guid id);
        
        public KhachHang GetBySDT(string sdt);
        //End
        public bool Delete(Guid id);
        public bool Update(KhachHang khachHang);
        public List<KhachHang> GetAll();
        public Task<List<HoaDon>> GetAllHDKH(Guid idkh);
    }
}
