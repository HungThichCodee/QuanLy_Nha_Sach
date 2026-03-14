namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class ChiTietSanPhamViewModelAdmin
    {
        public Guid ID { get; set; }
        public string Ma { get; set; }
        public int SoLuong { get; set; }
        public int GiaGoc { get; set; }
        public int GiaBan { get; set; }
        public Guid? IDKhuyenMai { get; set; }
        public string? GiaTriKhuyenMai { get; set; }
        public int TrangThai { get; set; }
    }
}
