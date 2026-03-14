using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangVouchers
    {
        public IEnumerable<VoucherView> listvouchers { get; set; } = new List<VoucherView>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
