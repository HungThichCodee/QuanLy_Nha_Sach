
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface ILoaiSPRepository
    {

        Task<List<LoaiSP>> GetAllLoaiSP();
        Task<LoaiSP> GetLoaiSPById(Guid id);
        Task<LoaiSP> SaveLoaiSP(LoaiSPRequest lsp);
        Task<bool> DeleteLoaiSP(Guid id);
        bool CheckTrungLoaiSP(LoaiSPRequest lsp);
        Task<LoaiSP> AddSpCha(Guid idLoaiSPCha, string ten, int trangthai);

        Task DeletepermanentlyLoaiSPCon(Guid id);
        Task DeletepermanentlyLoaiSPCha(Guid id);

    }
}