using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IDanhGiaRepository
    {
        Task<DanhGia> SaveDanhGia(DanhGia danhGia);
        Task<List<ChiTietHoaDon>> GetHDCTDaDanhGia(Guid idkh);
        Task<List<ChiTietHoaDon>> GetHDCTChuaDanhGia(Guid idkh);
        Task<List<DanhGiaViewModel>> GetDanhGiaByIdSanPham(Guid idsp);
        Task<List<DanhGiaViewModel>> GetDanhGiaByIdBthe(Guid idbt);
        Task<bool> AnDanhGia(Guid id);
        public bool UpdateDanhGia(Guid idCTHD, int soSao, string? binhLuan);
    }
}
