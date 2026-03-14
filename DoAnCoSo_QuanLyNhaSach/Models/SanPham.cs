using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class SanPham
    {
        public Guid ID { get; set; }
        [StringLength(200, ErrorMessage = "Ten san pham khong duoc dai qua 200 tu.")]
        public string Ten { get; set; }
        public string? Ma { get; set; }
        public string? MoTa { get; set; }
        public int TrangThai { get; set; }

        public Guid IDLoaiSP { get; set; }
        public Guid IDTacGia { get; set; }
        public virtual LoaiSP? LoaiSP { get; set; }
        public virtual TacGia TacGia { get; set; }
        public virtual IEnumerable<ChiTietSanPham> ChiTietSanPhams { get; set; }
        public virtual IEnumerable<Anh> Anhs { get; set; }
    }
}
