namespace DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham
{
    public class ThuocTinhRequest
    {
        public Guid ID { get; set; }
        public string Ten { get; set; }
        public int TrangThai { get; set; }
        public List<GiaTriRequest>? GiaTriRequests { get; set; }
    }
}
