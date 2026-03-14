using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IAllRepository<T>
    {

        public List<T> GetAll();
        public bool Add(T item);
        public bool Update(T item);
        public bool Delete(T item);

    }
}
