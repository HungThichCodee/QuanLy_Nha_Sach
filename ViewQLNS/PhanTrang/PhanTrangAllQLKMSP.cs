using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangAllQLKMSP
    {
        public IEnumerable<AllViewSp> listallsp { get; set; }=new  List<AllViewSp>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
