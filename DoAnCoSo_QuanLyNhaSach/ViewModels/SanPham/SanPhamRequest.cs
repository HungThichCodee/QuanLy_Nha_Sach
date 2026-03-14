using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class SanPhamRequest
    {
        [Required]
        public string Ten { get; set; }
        public string? MoTa { get; set; }
        [Required]
        public string TenTacGia { get; set; }

        public string TenLoaiSPCha { get; set; }
        public string TenLoaiSPCon { get; set; }
    }
}
