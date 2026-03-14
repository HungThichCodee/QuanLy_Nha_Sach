

using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;

namespace DoAnCoSo_QuanLyNhaSach.IRepositories
{
    public interface IVoucherRepository
    {
        public bool Add(VoucherView voucherview);
        public bool Update(Guid id,VoucherView voucherview);
        public bool Delete(Guid Id);
        public Voucher GetById(Guid Id);
        public List<Voucher> GetAll();
        public Voucher? GetVoucherByMa(string ma);
        public List<Voucher> GetAllVoucherByTien(int tongTien);

    }
}
