namespace DoAnCoSo_QuanLyNhaSach.ViewModels
{
    public class ChiTietSanPhamViewModel
    {
        public Guid ID { get; set; }
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public int GiaBan { get; set; }
        public int GiaGoc { get; set; }
        public int TrangThai { get; set; }
        public string? Anh { get; set; }
        public string? MaCTSP { get; set; }
        public int? GiaTriKM { get; set; }
        public int? TrangThaiKM { get; set; }
    }
}
