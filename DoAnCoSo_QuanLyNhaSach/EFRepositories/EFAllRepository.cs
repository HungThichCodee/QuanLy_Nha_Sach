using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DoAnCoSo_QuanLyNhaSach.EFRepositories
{
    public class EFAllRepository<T> : IAllRepository<T> where T : class
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<T> dbset;
        public EFAllRepository()
        {

        }
        public EFAllRepository(ApplicationDbContext context, DbSet<T> dbset)
        {
            this.context = context;
            this.dbset = dbset;
        }
        public bool Add(T item)
        {
            try
            {
                dbset.Add(item);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(T item)
        {
            try
            {
                dbset.Remove(item);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public List<T> GetAll()
        {
            return dbset.ToList();
        }
        public bool Update(T item)
        {
            try
            {
                dbset.Update(item);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
