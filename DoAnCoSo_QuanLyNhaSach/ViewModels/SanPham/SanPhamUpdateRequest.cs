using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class SanPhamUpdateRequest
    {
        public Guid ID { get; set; }
        [Required]
        public string Ten { get; set; }
        public string MoTa { get; set; }
        [Required]
        public string TenTacGia{ get; set; }
        [Required]
        public string TenLoaiSPCha { get; set; }
        public string TenLoaiSPCon { get; set; }
    }
}
