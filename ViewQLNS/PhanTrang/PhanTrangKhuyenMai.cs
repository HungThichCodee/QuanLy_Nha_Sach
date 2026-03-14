

using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangKhuyenMai
    {
        public IEnumerable<KhuyenMaiView> listkms { get; set; } = new List<KhuyenMaiView>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
