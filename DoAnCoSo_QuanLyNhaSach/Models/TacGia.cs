using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class TacGia
    {
        public Guid ID { get; set; }
        [StringLength(200, ErrorMessage = "Tên không được vượt quá 200 kí tự ")]
        public string Ten { get; set; }
        public int TrangThai { get; set; }
        public virtual IEnumerable<SanPham> SanPhams { get; set; }
    }
}
