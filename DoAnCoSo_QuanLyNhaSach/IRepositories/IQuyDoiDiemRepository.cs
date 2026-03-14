
using DoAnCoSo_QuanLyNhaSach.Models;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IQuyDoiDiemRepository
    {
        public bool Add(int TiLeTichDiem,int TiLeTieuDiem,int TrangThai);
        public bool Update(Guid Id,  int TrangThai);
        public bool Delete(Guid Id);
        public QuyDoiDiem GetById(Guid Id);
        public List<QuyDoiDiem> GetAll();
    }
}
