using System.ComponentModel.DataAnnotations;

namespace DoAnCoSo_QuanLyNhaSach.ViewModels
{
    public class AllViewSp
    {
        [Key]
        public Guid ID { get; set; }
        [StringLength(40, ErrorMessage = "Ten san pham khong duoc dai qua 40 tu.")]
        public string? MaSP { get; set; }
        public int SoLuongCTSP { get; set; }
        public string Ten { get; set; }
        [Required]
        public string MoTa { get; set; }
        public string? TenAnh { get; set; }
        public int TrangThai { get; set; }
        public int TongSoSao { get; set; }
        public int TongDanhGia { get; set; }
        public Guid? IdKhuyenMai { get; set; }
        public int GiaBan { get; set; }
        public Guid IDLoaiSP { get; set; }
        public Guid? IDLoaiSPCha { get; set; }
        public Guid IDTacGia { get; set; }
    }
}
