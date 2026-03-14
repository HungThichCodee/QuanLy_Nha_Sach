using System.Reflection;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace DoAnCoSo_QuanLyNhaSach.Models
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext() { }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public DbSet<ChiTietSanPham> ChiTietSanPhams { get; set; }
        public DbSet<TacGia> TacGias { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<LichSuTichDiem> LichSuTichDiems { get; set; }
        public DbSet<LoaiSP> LoaiSPs { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<QuyDoiDiem> QuyDoiDiems { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<Anh> Anhs { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<LoaiSP>()
            //   .HasOne(l => l.LoaiSPCha) // LoaiSP có một LoaiSPCha
            //   .WithMany() // Không cần chỉ định danh sách con
            //   .HasForeignKey(l => l.IDLoaiSPCha) // Khóa ngoại
            //   .OnDelete(DeleteBehavior.Restrict); // Chỉ định hành vi không xóa khi có ràng buộc

            //// Cấu hình mối quan hệ một-một giữa ChiTietHoaDon và DanhGia
            //modelBuilder.Entity<ChiTietHoaDon>()
            //    .HasOne(c => c.DanhGia) // ChiTietHoaDon có một DanhGia
            //    .WithOne(d => d.ChiTietHoaDon) // DanhGia có một ChiTietHoaDon
            //    .HasForeignKey<DanhGia>(d => d.ID); // Sử dụng ID của DanhGia làm khóa ngoại

            //// Cấu hình mối quan hệ một-một giữa GioHang và KhachHang
            //modelBuilder.Entity<GioHang>()
            //    .HasOne(g => g.KhachHang) // GioHang có một KhachHang
            //    .WithOne(k => k.GioHang) // KhachHang có một GioHang
            //    .HasForeignKey<GioHang>(g => g.IDKhachHang); // Chỉ định khóa ngoại

            //// Đảm bảo rằng IDKhachHang là khóa chính
            //modelBuilder.Entity<GioHang>()
            //    .HasKey(g => g.IDKhachHang); // Đặt IDKhachHang là khóa chính

            modelBuilder.Entity<Anh>()
              .ToTable("Anh")
              .HasKey(x => x.ID);
            modelBuilder.Entity<Anh>()
                .Property(x => x.DuongDan).HasColumnType("varchar(100)").IsRequired();
            modelBuilder.Entity<Anh>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();
            modelBuilder.Entity<Anh>()
                .HasOne(x => x.SanPham).WithMany(x => x.Anhs).HasForeignKey(x => x.IDSanPham);


            modelBuilder.Entity<TacGia>()
                .ToTable("TacGia")
                .HasKey(x => x.ID);
            modelBuilder.Entity<TacGia>()
                .Property(x => x.Ten).HasColumnType("nvarchar(20)").IsRequired();
            modelBuilder.Entity<TacGia>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();

            modelBuilder.Entity<ChiTietGioHang>()
                .ToTable("ChiTietGioHang")
                .HasKey(x => x.ID);
            modelBuilder.Entity<ChiTietGioHang>()
                .Property(x => x.SoLuong).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.ChiTietSanPham).WithMany(x => x.ChiTietGioHangs).HasForeignKey(x => x.IDCTSP);
            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.GioHang).WithMany(x => x.ChiTietGioHangs).HasForeignKey(x => x.IDNguoiDung);

            modelBuilder.Entity<ChiTietHoaDon>()
                .ToTable("ChiTietHoaDon")
                .HasKey(x => x.ID);
            modelBuilder.Entity<ChiTietHoaDon>()
                .Property(x => x.DonGia).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietHoaDon>()
                .Property(x => x.SoLuong).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietHoaDon>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(x => x.HoaDon).WithMany(x => x.ChiTietHoaDons).HasForeignKey(x => x.IDHoaDon).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(x => x.ChiTietSanPham).WithMany(x => x.ChiTietHoaDons).HasForeignKey(x => x.IDCTSP).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietSanPham>()
                .ToTable("ChiTietSanPham")
                .HasKey(x => x.ID);
            modelBuilder.Entity<ChiTietSanPham>()
                .Property(x => x.Ma).HasColumnType("nvarchar(100)").IsRequired();
            modelBuilder.Entity<ChiTietSanPham>()
                .Property(x => x.SoLuong).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietSanPham>()
                .Property(x => x.GiaBan).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietSanPham>()
                .Property(x => x.NgayTao).HasColumnType("datetime").IsRequired();
            modelBuilder.Entity<ChiTietSanPham>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();
            modelBuilder.Entity<ChiTietSanPham>()
                .HasOne(x => x.SanPham).WithMany(x => x.ChiTietSanPhams).HasForeignKey(x => x.IDSanPham);
            modelBuilder.Entity<ChiTietSanPham>()
                .HasOne(x => x.KhuyenMai).WithMany(x => x.ChiTietSanPhams).HasForeignKey(x => x.IDKhuyenMai);

            modelBuilder.Entity<DanhGia>()
                .ToTable("DanhGia")
                .HasKey(x => x.ID);
            modelBuilder.Entity<DanhGia>()
                .Property(x => x.BinhLuan).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<DanhGia>()
                .Property(x => x.Sao).HasColumnType("int");
            modelBuilder.Entity<DanhGia>()
                .Property(x => x.NgayDanhGia).HasColumnType("datetime");
            modelBuilder.Entity<DanhGia>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();
            modelBuilder.Entity<DanhGia>()
                .HasOne(x => x.ChiTietHoaDon).WithOne(x => x.DanhGia).HasForeignKey<ChiTietHoaDon>(x => x.ID).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GioHang>()
                .ToTable("GioHang")
                .HasKey(x => x.IDKhachHang);
            modelBuilder.Entity<GioHang>()
                .Property(x => x.NgayTao).HasColumnType("datetime");
            modelBuilder.Entity<GioHang>()
                .HasOne(x => x.KhachHang).WithOne(x => x.GioHang).HasForeignKey<KhachHang>();

            modelBuilder.Entity<HoaDon>()
                .ToTable("HoaDon")
                .HasKey(x => x.ID);
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.NgayTao).HasColumnType("datetime").IsRequired();
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.NgayThanhToan).HasColumnType("datetime");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.NgayNhanHang).HasColumnType("datetime");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.TenNguoiNhan).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.SDT).HasColumnType("nvarchar(10)");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.Email).HasColumnType("nvarchar(50)");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.DiaChi).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.GhiChu).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.TienShip).HasColumnType("int").IsRequired();
            modelBuilder.Entity<HoaDon>()
                .Property(x => x.TrangThaiGiaoHang).HasColumnType("int").IsRequired();
            modelBuilder.Entity<HoaDon>()
                .HasOne(x => x.NhanVien).WithMany(x => x.HoaDons).HasForeignKey(x => x.IDNhanVien).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<HoaDon>()
                .HasOne(x => x.Voucher).WithMany(x => x.HoaDons).HasForeignKey(x => x.IDVoucher).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KhachHang>()
                .ToTable("KhachHang")
                .HasKey(x => x.IDKhachHang);
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.Ten).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.Password).HasColumnType("varchar(MAX)");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.GioiTinh).HasColumnType("int");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.NgaySinh).HasColumnType("datetime");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.Email).HasColumnType("varchar(250)");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.DiaChi).HasColumnType("nvarchar(100)");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.SDT).HasColumnType("varchar(10)");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.DiemTich).HasColumnType("int");
            modelBuilder.Entity<KhachHang>()
                .Property(x => x.TrangThai).HasColumnType("int");

            modelBuilder.Entity<KhuyenMai>()
                .ToTable("KhuyenMai")
                .HasKey(x => x.ID);
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.Ten).HasColumnType("nvarchar(50)");
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.GiaTri).HasColumnType("int");
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.NgayApDung).HasColumnType("datetime");
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.NgayKetThuc).HasColumnType("datetime");
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.MoTa).HasColumnType("nvarchar(50)");
            modelBuilder.Entity<KhuyenMai>()
                .Property(x => x.TrangThai).HasColumnType("int");

            modelBuilder.Entity<LichSuTichDiem>()
                .ToTable("LichSuTichDiem")
                .HasKey(x => x.ID);
            modelBuilder.Entity<LichSuTichDiem>()
                .Property(x => x.Diem).HasColumnType("int");
            modelBuilder.Entity<LichSuTichDiem>()
                .Property(x => x.TrangThai).HasColumnType("int");
            modelBuilder.Entity<LichSuTichDiem>()
                .HasOne(x => x.KhachHang).WithMany(x => x.LichSuTichDiems).HasForeignKey(x => x.IDKhachHang);
            modelBuilder.Entity<LichSuTichDiem>()
                .HasOne(x => x.QuyDoiDiem).WithMany(x => x.LichSuTichDiems).HasForeignKey(x => x.IDQuyDoiDiem);
            modelBuilder.Entity<LichSuTichDiem>()
                .HasOne(x => x.HoaDon).WithMany(x => x.LichSuTichDiems).HasForeignKey(x => x.IDHoaDon);

            modelBuilder.Entity<LoaiSP>()
                .ToTable("LoaiSP")
                .HasKey(x => x.ID);
            modelBuilder.Entity<LoaiSP>()
                .Property(x => x.Ten).HasColumnType("nvarchar(30)").IsRequired();
            modelBuilder.Entity<LoaiSP>()
                .Property(x => x.TrangThai).HasColumnType("int");
            modelBuilder.Entity<LoaiSP>()
                .HasOne(x => x.LoaiSPCha).WithMany().HasForeignKey(x => x.IDLoaiSPCha);

            modelBuilder.Entity<NhanVien>()
                .ToTable("NhanVien")
                .HasKey(x => x.ID);
            modelBuilder.Entity<NhanVien>()
                .Property(x => x.Ten).HasColumnType("nvarchar(20)").IsRequired();
            modelBuilder.Entity<NhanVien>()
                .Property(x => x.Email).HasColumnType("nvarchar(100)").IsRequired();
            modelBuilder.Entity<NhanVien>()
                .Property(x => x.SDT).HasColumnType("nvarchar(20)").IsRequired();
            modelBuilder.Entity<NhanVien>()
                .Property(x => x.DiaChi).HasColumnType("nvarchar(20)").IsRequired();
            modelBuilder.Entity<NhanVien>()
                .Property(x => x.TrangThai).HasColumnType("int");
            modelBuilder.Entity<NhanVien>()
                .HasOne(x => x.VaiTro).WithMany(x => x.NhanViens).HasForeignKey(x => x.IDVaiTro);
            modelBuilder.Entity<NhanVien>()
                .HasData(new NhanVien() { ID = new Guid("2EC27AB7-5F67-4ED5-AE67-52F9C9726EBF"), Ten = "Admin", Email = "admin@gmail.com", SDT = "0985143915", DiaChi = "Ha Noi", TrangThai = 1, IDVaiTro = new Guid("B4996B2D-A343-434B-BFE9-09F8EFBB3852"), PassWord = "$2a$10$Dtd69oylpK55KA0dSj5x/uAp3OqpPZaLezJGVbdrR9OIIQxOAJavS" });

            modelBuilder.Entity<QuyDoiDiem>()
                .ToTable("QuyDoiDiem")
                .HasKey(x => x.ID);
            modelBuilder.Entity<QuyDoiDiem>()
                .Property(x => x.TiLeTichDiem).HasColumnType("int");
            modelBuilder.Entity<QuyDoiDiem>()
                .Property(x => x.TiLeTieuDiem).HasColumnType("int");
            modelBuilder.Entity<QuyDoiDiem>()
                .Property(x => x.TrangThai).HasColumnType("int");
            modelBuilder.Entity<QuyDoiDiem>()
                .HasData(new QuyDoiDiem() { ID = new Guid("16BD37C4-CEF0-4E92-9BB5-511C43D99037"), TiLeTichDiem = 0, TiLeTieuDiem = 0, TrangThai = 1 });

            modelBuilder.Entity<SanPham>()
                .ToTable("SanPham")
                .HasKey(x => x.ID);
            modelBuilder.Entity<SanPham>()
                .Property(x => x.Ten).HasColumnType("nvarchar(200)").IsRequired();
            modelBuilder.Entity<SanPham>()
                .Property(x => x.Ma).HasColumnType("nvarchar(10)").IsRequired();
            modelBuilder.Entity<SanPham>()
                .Property(x => x.MoTa).HasColumnType("nvarchar(max)").IsRequired();
            modelBuilder.Entity<SanPham>()
                .Property(x => x.TrangThai).HasColumnType("int").IsRequired();
            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.LoaiSP).WithMany(x => x.SanPhams).HasForeignKey(x => x.IDLoaiSP);
            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.TacGia).WithMany(x => x.SanPhams).HasForeignKey(x => x.IDTacGia);

            modelBuilder.Entity<VaiTro>()
                .ToTable("VaiTro")
                .HasKey(x => x.ID);
            modelBuilder.Entity<VaiTro>()
                .Property(x => x.Ten).HasColumnType("nvarchar(20)").IsRequired();
            modelBuilder.Entity<VaiTro>()
                .Property(x => x.TrangThai).HasColumnType("int");
            modelBuilder.Entity<VaiTro>()
                .HasData(new VaiTro() { ID = new Guid("B4996B2D-A343-434B-BFE9-09F8EFBB3852"), Ten = "Admin", TrangThai = 1 });
            modelBuilder.Entity<VaiTro>()
                .HasData(new VaiTro() { ID = new Guid("952c1a5d-74ff-4daf-ba88-135c5440809c"), Ten = "Nhân viên", TrangThai = 1 });

            modelBuilder.Entity<Voucher>()
                .ToTable("Voucher");
            modelBuilder.Entity<Voucher>()
                .HasKey(x => x.ID);
            modelBuilder.Entity<Voucher>()
                .Property(x => x.Ten).HasColumnType("nvarchar(50)");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.HinhThucGiamGia).HasColumnType("int");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.SoTienCan).HasColumnType("int");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.GiaTri).HasColumnType("int");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.NgayApDung).HasColumnType("datetime");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.NgayKetThuc).HasColumnType("datetime");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.SoLuong).HasColumnType("int");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.MoTa).HasColumnType("nvarchar(50)");
            modelBuilder.Entity<Voucher>()
                .Property(x => x.TrangThai).HasColumnType("int");
        }
    }
}