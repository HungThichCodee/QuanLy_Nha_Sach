

using DoAnCoSo_QuanLyNhaSach.Models;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangNhanVien
    {
        public IEnumerable<NhanVien> listNv { get; set; } = new List<NhanVien>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
