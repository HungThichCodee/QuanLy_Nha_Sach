

using DoAnCoSo_QuanLyNhaSach.Models;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IThongKeSanPhamRepository
    {
        Task<List<SanPham>> Top10SanPhamTrongNgay(DateTime date);
        Task<List<SanPham>> Top10SanPhamTrongThang(int month, int year);
        Task<List<SanPham>> Top10SanPhamTrongNam(int year);

    }
}
