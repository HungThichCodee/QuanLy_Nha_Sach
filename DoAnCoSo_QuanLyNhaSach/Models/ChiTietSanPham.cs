namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class ChiTietSanPham
    {
        public Guid ID { get; set; }
        public string? Ma { get; set; }
        public int SoLuong { get; set; }
        public int GiaBan { get; set; }
        public DateTime NgayTao { get; set; }
        public int TrangThai { get; set; }
        // 1 - mặc định
        // 2 - ko mặc định
        // 0 - xóa
        public Guid IDSanPham { get; set; }
        public Guid? IDKhuyenMai { get; set; }
       
        public virtual KhuyenMai? KhuyenMai { get; set; }
        public virtual SanPham SanPham { get; set; }
        public virtual IEnumerable<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public virtual IEnumerable<ChiTietGioHang> ChiTietGioHangs { get; set; }
        
    }
}
