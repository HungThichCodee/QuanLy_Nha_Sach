using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IChiTietHoaDonRepository
    {
        public List<ChiTietHoaDon> GetAllCTHoaDon();
        public Task<bool> SaveCTHoaDon(HoaDonChiTietRequest chiTietHoaDon);
        public Task<bool> UpdateSL(Guid id, int sl);
        public Task<bool> DeleteCTHoaDon(Guid id);
        public Task<List<HoaDonChiTietViewModel>> GetHDCTByIdHD(Guid idhd);

    }
}
