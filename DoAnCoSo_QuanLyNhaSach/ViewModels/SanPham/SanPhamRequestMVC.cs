namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class SanPhamRequestMVC
    {
        public string Ten { get; set; }
        public string LoaiSP { get; set; }
        public string Mota { get; set; }
        public List<string> ThuocTinhs { get; set; }
        public List<GiaTriRequestMVC> GiaTris { get; set; }
    }
}
