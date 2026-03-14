using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangKhachHang
    {
        public IEnumerable<KhachHangView> listkh { get; set; } = new List<KhachHangView>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}