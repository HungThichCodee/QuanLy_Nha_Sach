

using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangBienThe
    {
        public IEnumerable<ChiTietSanPhamViewModel> listbienthes { get; set; }=new  List<ChiTietSanPhamViewModel>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
