using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.EntityFrameworkCore;

namespace DoAnCoSo_QuanLyNhaSach.EFRepositories
{
    public class EFGioHangRepository : IGioHangRepository
    {
        private readonly IAllRepository<GioHang> repos;
        private readonly ApplicationDbContext context;
        private readonly ISanPhamRepository _sanPhamRepository;
        public EFGioHangRepository(ISanPhamRepository sanPhamRepository, ApplicationDbContext dbContext)
        {
            repos = new EFAllRepository<GioHang>(dbContext, dbContext.GioHangs);
            _sanPhamRepository = sanPhamRepository;
            this.context = dbContext;
            
        }
        public bool Add(Guid IdKhachHang, DateTime ngaytao)
        {
            GioHang gioHang = new GioHang();
            gioHang.IDKhachHang = IdKhachHang;
            gioHang.NgayTao = ngaytao;
            return repos.Add(gioHang);
        }

        public bool Delete(Guid Id)
        {
            var gioHang = repos.GetAll().FirstOrDefault(x => x.IDKhachHang == Id);
            if (gioHang != null)
            {
                return repos.Delete(gioHang);
            }
            else
            {
                return false;
            }
        }

        public List<GioHang> GetAll()
        {
            return repos.GetAll().ToList();
        }

        public GioHang GetById(Guid Id)
        {
            return repos.GetAll().FirstOrDefault(x => x.IDKhachHang == Id);
        }

        public bool Update(Guid Id, DateTime ngaytao)
        {
            var gioHang = repos.GetAll().FirstOrDefault(x => x.IDKhachHang == Id);
            if (gioHang != null)
            {
                gioHang.NgayTao = ngaytao;
                return repos.Update(gioHang);
            }
            else
            {
                return false;
            }
        }
        public GioHangViewModel GetCart(List<GioHangRequest> request)
        {
            var response = new GioHangViewModel();
            long tongTien = 0;
            ChiTietSanPhamViewModel chiTietSanPham;
            foreach (var item in request)
            {
                chiTietSanPham = _sanPhamRepository.GetChiTietSanPhamByID(item.IDChiTietSanPham);
                if (chiTietSanPham == null)
                {
                    // Xử lý trường hợp không tìm thấy, ví dụ: bỏ qua hoặc báo lỗi
                    continue;
                }
                item.DonGia = chiTietSanPham.GiaBan;
                item.Ten = chiTietSanPham.Ten;
                //item.MauSac = chiTietSanPham.MauSac;
                //item.KichCo = chiTietSanPham.KichCo;
                item.Anh = chiTietSanPham.Anh;
                item.HetHang = chiTietSanPham.SoLuong < item.SoLuong ? false : chiTietSanPham.TrangThai < 1 ? false : true;
                tongTien += item.DonGia.Value * item.SoLuong;
            }
            response.GioHangs = request;
            response.TongTien = tongTien;
            return response;
        }
        public GioHangViewModel GetCartLogin(string idNguoiDung)
        {
            var lstChiTietGioHang = context.ChiTietGioHangs.Where(x => x.IDNguoiDung == new Guid(idNguoiDung)).ToList();
            ChiTietSanPhamViewModel chiTietSanPham;
            List<GioHangRequest> lst = new List<GioHangRequest>();
            var response = new GioHangViewModel();
            long tongTien = 0;
            foreach (var item in lstChiTietGioHang)
            {
                chiTietSanPham = _sanPhamRepository.GetChiTietSanPhamByID(item.IDCTSP);
                lst.Add(new GioHangRequest() { IDChiTietSanPham = chiTietSanPham.ID, SoLuong = item.SoLuong, DonGia = chiTietSanPham.GiaBan, Ten = chiTietSanPham.Ten, Anh = chiTietSanPham.Anh, HetHang = chiTietSanPham.SoLuong < item.SoLuong ? false : true });
                tongTien += chiTietSanPham.GiaBan * item.SoLuong;
            }
            response.GioHangs = lst;
            response.TongTien = tongTien;
            return response;
        }
        public async Task<bool> AddCart(ChiTietGioHang chiTietGioHang)
        {
            try
            {
                var temp = context.ChiTietGioHangs.FirstOrDefault(x => x.IDNguoiDung == chiTietGioHang.IDNguoiDung && x.IDCTSP == chiTietGioHang.IDCTSP);
                if (temp != null)
                {
                    temp.SoLuong += chiTietGioHang.SoLuong;
                    context.ChiTietGioHangs.Update(temp);
                }
                else
                {
                    context.ChiTietGioHangs.Add(chiTietGioHang);
                }
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public async Task<bool> DeleteCart(Guid idNguoiDung)
        {
            
            try
            {
                var lstChiTietGioHang = await context.ChiTietGioHangs
                    .Where(x => x.IDNguoiDung == idNguoiDung)
                    .ToListAsync();

                if (lstChiTietGioHang.Count == 0)
                {
                    // Không có phần tử để xóa, trả về true luôn
                    return true;
                }

                context.ChiTietGioHangs.RemoveRange(lstChiTietGioHang);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                // Có thể log lỗi ở đây, ví dụ:
                Console.WriteLine($"Lỗi DeleteCart: {e.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteCartAsync(Guid idNguoiDung)
        {
            try
            {
                var temp = context.ChiTietGioHangs.FirstOrDefault(x => x.IDNguoiDung == idNguoiDung);
                context.ChiTietGioHangs.Remove(temp);
                await context.SaveChangesAsync();
                return true;

            }
            catch { return false; }
        }

        public async Task<bool> DeleteCartbyIDCTSP(Guid idctsp, Guid idNguoiDung)
        {
            try
            {
                var lstChiTietGioHang = context.ChiTietGioHangs.Where(x => x.IDNguoiDung == idNguoiDung && x.IDCTSP == idctsp);
                context.ChiTietGioHangs.RemoveRange(lstChiTietGioHang);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> UpdateCart(Guid idctsp, int soluong, Guid idNguoiDung)
        {
            try
            {
                ChiTietGioHang lstChiTietGioHang = context.ChiTietGioHangs.First(x => x.IDNguoiDung == idNguoiDung && x.IDCTSP == idctsp);
                lstChiTietGioHang.SoLuong = soluong;
                context.ChiTietGioHangs.Update(lstChiTietGioHang);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
