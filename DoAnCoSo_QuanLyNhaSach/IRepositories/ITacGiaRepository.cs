using DoAnCoSo_QuanLyNhaSach.Models;

namespace AppAPI.IServices
{
    public interface ITacGiaRepository
    {
            Task<TacGia> AddTacGia(string ten, int trangthai);
            Task<TacGia> GetTacGiaById(Guid id);
            Task<bool> DeleteTacGia(Guid id);
            Task<TacGia> UpdateTacGia(Guid id, string ten, int trangthai);
            Task<List<TacGia>> GetAllTacGia();
    }
}
