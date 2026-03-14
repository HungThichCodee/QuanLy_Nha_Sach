using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class ChiTietSanPhamRequest
    {
        public Guid IDChiTietSanPham { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm")]
        public int? SoLuong { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Giá bán không được âm")]
        public int? GiaBan { get; set; }
    }
}
