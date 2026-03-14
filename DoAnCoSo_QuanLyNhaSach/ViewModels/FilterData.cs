namespace DoAnCoSo_QuanLyNhaSach.ViewModels
{
    public class FilterData
    {
        public List<string>? priceRange { get; set; }
        public string? search { get; set; }
        public List<string>? loaiSP { get; set; }
        public List<Guid>? tacgia { get; set; }
        public string? sortSP { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
        public int? minPrice { get; set; }
        public int? maxPrice { get; set; }
        public string? loaiSPCha { get; set; }
        public string? loaiSPCon { get; set; }
    }
}
