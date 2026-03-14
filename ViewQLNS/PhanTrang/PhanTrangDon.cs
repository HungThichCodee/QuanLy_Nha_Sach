

using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangDon
    {
        public IEnumerable<ListDon> listdon { get; set; } = new List<ListDon>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
