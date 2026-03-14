

using DoAnCoSo_QuanLyNhaSach.Models;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangVaiTro
    {
        public IEnumerable<VaiTro> listvts { get; set; } = new List<VaiTro>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
