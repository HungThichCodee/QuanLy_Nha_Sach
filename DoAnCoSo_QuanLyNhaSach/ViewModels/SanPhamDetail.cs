using System.ComponentModel.DataAnnotations;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels
{
    public class SanPhamDetail
    {
        public Guid ID { get; set; }
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public int TrangThai { get; set; }
        public string LoaiSP { get; set; }
        public List<string> ListImage { get; set; }// Toàn bộ Bt
        public List<ThuocTinhRequest> ThuocTinhs { get; set; }
        public List<ChiTietSanPhamViewModel> BienThes { get; set; }
    }
}
