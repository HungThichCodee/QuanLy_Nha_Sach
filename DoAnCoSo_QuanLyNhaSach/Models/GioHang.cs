using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class GioHang
    {
        [Key]
        public Guid IDKhachHang { get; set; }
        public DateTime NgayTao { get; set; }
        public virtual KhachHang? KhachHang { get; set; }
        public virtual IEnumerable<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}
