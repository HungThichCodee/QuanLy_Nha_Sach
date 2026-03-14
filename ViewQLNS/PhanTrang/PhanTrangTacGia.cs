

using DoAnCoSo_QuanLyNhaSach.Models;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangTacGia
    {
        public IEnumerable<TacGia> listNv { get; set; } = new List<TacGia>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
