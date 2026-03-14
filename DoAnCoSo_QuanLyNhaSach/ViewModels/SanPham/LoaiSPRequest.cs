namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class LoaiSPRequest
    {
        public Guid ID { get; set; }
        public string Ten { get; set; }
        public int TrangThai { get; set; }
        public Guid? IDLoaiSPCha { get; set; }
    }
}
