namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class Anh
    {
        public Guid ID { get; set; }
        public string? DuongDan { get; set; }
        public int TrangThai { get; set; }
        public Guid? IDSanPham { get; set; }   
        public virtual SanPham? SanPham { get; set; }
        
    }
}
