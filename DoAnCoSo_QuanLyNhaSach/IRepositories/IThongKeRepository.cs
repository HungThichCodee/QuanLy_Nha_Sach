
using DoAnCoSo_QuanLyNhaSach.ViewModels.ThongKe;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IThongKeRepository
    {
       
        decimal DoanhThuNgay(DateTime date);
        decimal DoanhThuThang(int month, int year);
        decimal DoanhThuNam(int year);
        ThongKeViewModel ThongKe(string startDate, string endDate);
        List<ThongKeSanPham> ThongKeSanPham();
    }
}
