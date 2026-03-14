

using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace ViewQLNS.PhanTrang
{
    public class PhanTrangCTSPBySP
    {
        public IEnumerable<AllViewCTSP> listallctspbysp { get; set; } = new List<AllViewCTSP>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
