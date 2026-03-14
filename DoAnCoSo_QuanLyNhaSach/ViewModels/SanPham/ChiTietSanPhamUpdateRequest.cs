namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class ChiTietSanPhamUpdateRequest
    {
        public Guid IDSanPham { get; set; }
        public string? Ma { get; set; }
        public List<ChiTietSanPhamRequest> ChiTietSanPhams { get; set; }
        public string? TrangThai { get; set; }
        public int? Location { get; set; }
    }
}
