using DoAnCoSo_QuanLyNhaSach.ViewModels.ThongKe;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangThongKeKH
    {
        public IEnumerable<ThongKeKHMuaNhieu> listkhs { get; set; } = new List<ThongKeKHMuaNhieu>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
