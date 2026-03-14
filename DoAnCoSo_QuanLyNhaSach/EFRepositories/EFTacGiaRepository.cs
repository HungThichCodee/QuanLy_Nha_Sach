using AppAPI.IServices;
using DoAnCoSo_QuanLyNhaSach.Models;
using Microsoft.EntityFrameworkCore;

namespace DoAnCoSo_QuanLyNhaSach.EFRepositories
{
    public class EFTacGiaRepository : ITacGiaRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public EFTacGiaRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        
        public async Task<TacGia> AddTacGia(string ten, int trangthai)
        {
            try
            {
                var existingColor = await _dbContext.TacGias.FirstOrDefaultAsync(x => x.Ten.Trim().ToUpper() == ten.Trim().ToUpper());
                if (existingColor != null)
                {
                    return null;
                }
                TacGia kc = new TacGia()
                {
                    ID = Guid.NewGuid(),
                    Ten = ten,
                    TrangThai = 1
                };
                _dbContext.TacGias.Add(kc);
                _dbContext.SaveChanges();
                return kc;

            }
            catch (Exception)
            {

                throw;

            }
        }

        public async Task<TacGia> GetTacGiaById(Guid id)
        {
            try
            {
                var nv = await _dbContext.TacGias.FirstOrDefaultAsync(nv => nv.ID == id);
                return nv;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<bool> DeleteTacGia(Guid id)
        {

            try
            {
                var nv = await _dbContext.TacGias.FirstOrDefaultAsync(nv => nv.ID == id);
                if (nv != null)
                {
                    _dbContext.TacGias.Remove(nv);
                    _dbContext.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<TacGia> UpdateTacGia(Guid id, string ten, int trangthai)
        {

            try
            {
                var nv = await _dbContext.TacGias.FirstOrDefaultAsync(x => x.ID == id);
                if (nv != null)
                {
                    var existingColor = await _dbContext.TacGias.FirstOrDefaultAsync(x => x.Ten.Trim().ToUpper() == ten.Trim().ToUpper());
                    if (existingColor != null)
                    {
                        return null; // Trả về null để báo hiệu tên trùng
                    }
                    nv.Ten = ten;
                    nv.TrangThai = 1;
                    _dbContext.TacGias.Update(nv);
                    _dbContext.SaveChanges();
                    return nv;
                }

                return null;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<List<TacGia>> GetAllTacGia()
        {
            try
            {
                return await _dbContext.TacGias.OrderByDescending(x => x.TrangThai).ToListAsync();
            }
            catch (Exception)
            {

                throw;

            }
        }
        
    }
}
