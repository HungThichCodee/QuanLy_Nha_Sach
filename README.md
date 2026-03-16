## Project Overview / Tổng quan dự án

This repository implements a **bookstore management and e‑commerce system** with:

- **`DoAnCoSo_QuanLyNhaSach`**: ASP.NET Core Web API project exposing business logic and data access.
- **`ViewQLNS`**: ASP.NET Core MVC project providing the web UI that consumes the API via `HttpClient`.

Hệ thống hiện thực hóa một **nền tảng quản lý nhà sách và bán hàng trực tuyến** gồm:

- **`DoAnCoSo_QuanLyNhaSach`**: dự án Web API chứa toàn bộ nghiệp vụ, truy cập dữ liệu và các endpoint REST.
- **`ViewQLNS`**: dự án MVC hiển thị giao diện web và gọi API thông qua `HttpClient`.

The system supports both **online ordering** and **in‑store POS selling**, customer accounts with loyalty points, vouchers/discounts, and an admin area for day‑to‑day store operations.  
Hệ thống hỗ trợ **bán hàng online và bán tại quầy (POS)**, tài khoản khách hàng với **tích điểm, voucher/khuyến mãi**, cùng khu vực **quản trị viên** để vận hành cửa hàng hàng ngày.

---

## Key Features / Tính năng nổi bật

- **Separated API and MVC layers**
  - Backend Web API (`DoAnCoSo_QuanLyNhaSach`) with REST‑style controllers (e.g. `SanPhamController`, `HoaDonController`, `GioHangController`, `KhachHangController`).
  - Frontend MVC (`ViewQLNS`) that calls the API from controllers such as `TrangChuController`, `CartController`, `CheckOutController`, `AccountController`, `AdminController`.

- **Online and in‑store selling (POS)**
  - Online shopping flow: product catalog → cart (`CartController`) → checkout (`CheckOutController`) → order history (`AccountController`).
  - In‑store POS flow: `BanHangTaiQuayController` (MVC) and `HoaDonController` API endpoints like `CreateHoaDonOffline` and `GetAllHDCho` for managing offline bills.

- **Customer loyalty & points**
  - Entities: `KhachHang`, `LichSuTichDiem`, `QuyDoiDiem`.
  - Loyalty logic implemented in `EFQuanLyNguoiDungRepository.UseDiemTich` and used by `CheckOutController.UseDiemTich`.
  - Points are accumulated and can be converted to discounts based on configurable ratios in `QuyDoiDiem`.

- **Vouchers and promotions**
  - Entities: `Voucher`, `KhuyenMai`.
  - API controllers: `VoucherController`, `KhuyenMaiController`, and voucher‑aware invoice logic in `HoaDonController`.
  - MVC side: voucher apply and suggestion endpoints in `CheckOutController.UseVoucher` and `GetAllVoucherByTien`, plus management UIs in `VouchersController` and `QuanLyKMController`.

- **Statistics and reporting**
  - API controllers: `ThongKeController`, `ThongKeSanPhamController`, `ThongKeKhachHangController`.
  - MVC controllers: `ThongKeController`, `ThongKeTestController`, `QuanLyHoaDonController`, `AdminController`.
  - Uses `EFThongKeRepository`, `EFThongKeSanPhamRepository`, `EFThongKeKhachHangRepository` with chart data rendered via Chart.js and custom views for revenue, customer activity, and product performance.

- **Authentication, roles and security**
  - User and employee accounts stored in `KhachHang` and `NhanVien`.
  - Passwords are **hashed with BCrypt** in `EFQuanLyNguoiDungRepository`, `KhachHangController`, and `EFNhanVienRepository` (using `BCrypt.Net.BCrypt` for both hashing and verification).
  - Application‑level role handling via `VaiTro` entity and `LoginViewModel.vaiTro` (e.g. routing customers vs. admin staff in `AccountController`).

- **Email notifications**
  - SMTP via two implementations:
    - `EFMailRepository` using **MailKit** and `MailSettings` (configured through `MailSettings` section).
    - `EFQuanLyNguoiDungRepository.SendEmail` using `System.Net.Mail.SmtpClient`.
  - Checkout emails for order confirmations sent from `CheckOutController` using `IEmailSender`.

- **Payments**
  - **VNPay integration** implemented in `CheckOutController` with redirect‑based payment flow and callback handling in `PaymentCallBack`.
  - COD (Cash on Delivery) flow also supported in the same controller.

---

## Technology Stack / Công nghệ sử dụng

- **Language**
  - C# 12 (targeting **.NET 9.0** in both projects).

- **Backend**
  - ASP.NET Core Web API (`DoAnCoSo_QuanLyNhaSach`).
  - **Entity Framework Core** (SQL Server provider) for data access (`ApplicationDbContext`, Code First + migrations).
  - Swashbuckle (`Swashbuckle.AspNetCore`) for Swagger/OpenAPI (`Program.cs` config).

- **Frontend**
  - ASP.NET Core MVC (`ViewQLNS`).
  - Client‑side HTTP access via `HttpClient` in controllers (no SPA framework).
  - UI helpers and libraries:
    - X.PagedList / X.PagedList.Mvc.Core for server‑side paging.
    - Chart.js for dashboard charts.
    - Rotativa.AspNetCore for PDF generation/printing.
    - QRCoder for QR code generation.

- **Data and infrastructure**
  - Microsoft SQL Server (via `UseSqlServer` in `Program.cs`).
  - ClosedXML for Excel export.
  - Newtonsoft.Json for JSON serialization between MVC and API.

- **Security & email**
  - BCrypt.Net‑Core for password hashing and verification.
  - MailKit and System.Net.Mail for SMTP email sending.

---

## System Architecture / Kiến trúc hệ thống

- **API layer (`DoAnCoSo_QuanLyNhaSach`)**
  - Controllers are annotated with `[ApiController]` and `[Route("api/[controller]")]`.
  - Business logic is organized into repository interfaces under `IRepositories` and their EF implementations under `EFRepositories` (e.g. `ISanPhamRepository`/`EFSanPhamRepository`, `IHoaDonRepository`/`EFHoaDonRepository`).
  - `ApplicationDbContext` encapsulates the database schema and relationships and is registered in `Program.cs` using `AddDbContext<ApplicationDbContext>(UseSqlServer(...))`.

- **MVC layer (`ViewQLNS`)**
  - UI controllers (e.g. `TrangChuController`, `CartController`, `CheckOutController`, `AccountController`, `AdminController`) call the API over HTTP using `HttpClient` with base address `https://localhost:7270/api/`.
  - Session is used to store authenticated user info (`LoginInfor`) and drive UI behavior (e.g. menu visibility, cart access, account pages).
  - Payment, loyalty, and voucher flows are coordinated here, while persisting data through the Web API.

- **Cross‑cutting concerns**
  - CORS policy configured in `Program.cs` to allow the MVC app (`https://localhost:5001`) to reach the API.
  - Swagger UI enabled in development for the API.
  - JSON serialization configured with `AddNewtonsoftJson` to avoid reference loops.

---

## Database Schema / Mô hình dữ liệu

The schema is defined in `ApplicationDbContext` and EF Core configurations. Key entities:  
Sơ đồ cơ sở dữ liệu được định nghĩa trong `ApplicationDbContext` và các cấu hình EF Core. Các thực thể chính:

- **User & roles**
  - `KhachHang`: customer accounts, including `DiemTich` for loyalty points and contact details.
  - `NhanVien`: employees, linked to roles and invoices.
  - `VaiTro`: roles (e.g. admin, employee) used to distinguish access levels.

- **Catalog**
  - `SanPham`: core product table for books/items.
  - `LoaiSP`: category hierarchy (`LoaiSPCha` relationship).
  - `TacGia`: authors related to `SanPham`.
  - `ChiTietSanPham`: product variants including stock quantity, price, SKU (`Ma`), etc.
  - `Anh`: product images linked to `SanPham`.

- **Orders & cart**
  - `GioHang`: one‑to‑one cart per `KhachHang`.
  - `ChiTietGioHang`: cart line items, linked to `ChiTietSanPham` and `GioHang`.
  - `HoaDon`: orders with status fields (`TrangThaiGiaoHang`), shipping info, and financial fields.
  - `ChiTietHoaDon`: order line items linked to `HoaDon` and `ChiTietSanPham`.

- **Promotions & loyalty**
  - `KhuyenMai`: promotions applied to product variants.
  - `Voucher`: order‑level discount vouchers with `HinhThucGiamGia`, `GiaTri`, `SoTienCan`, validity dates, and quantity.
  - `QuyDoiDiem`: defines how points are earned and spent (`TiLeTichDiem`, `TiLeTieuDiem`).
  - `LichSuTichDiem`: tracks point accrual/spending per customer and links to `HoaDon`.

- **Reviews**
  - `DanhGia`: product reviews, linked one‑to‑one with `ChiTietHoaDon` to ensure only purchasers can review.

Relationships (one‑to‑one, one‑to‑many, and constraints) are configured explicitly inside `OnModelCreating` in `ApplicationDbContext`.

---

## Core Features / Chức năng cốt lõi

- **Product & catalog management**
  - CRUD operations for products, categories, authors, and product variants via API controllers (`SanPhamController`, `LoaiSPController`, `TacGiaController`) and admin MVC screens.
  - Product images and rich descriptions exposed in the storefront (`TrangChuController`, product detail views).

- **Shopping cart**
  - Cart data persisted per customer (`GioHang`, `ChiTietGioHang`) and manipulated through `GioHangController` API methods like `GetCartLogin`, `AddCart`, `UpdateCart`, `Deletebyid`.
  - MVC `CartController` provides views and JSON endpoints for adding/updating/removing items and computing totals.

- **Checkout & payments**
  - Checkout flow orchestrated in `CheckOutController.Order`, building `HoaDonViewModel` and posting to `HoaDonController.CreateHoaDon`.
  - Two payment methods: COD and VNPay (sandbox) with full redirect and callback handling in `PaymentCallBack`.
  - Email confirmation sent on successful payment using `IEmailSender` and customer email from `KhachHang`.

- **Order management**
  - Customers can view, filter, cancel, and confirm orders via actions in `AccountController` (`PurchaseOrder`, `PurchaseOrderDetail`, `GetHoaDonByTrangThai`, `HuyDonHang`, `DoiTraHang`, etc.).
  - API side supports status transitions and history queries in `HoaDonController` (`UpdateTrangThai`, `HuyHD`, `GiaoThanhCong`, `HoanHD`, `HoanTCHD`, `LichSuGiaoDich`).

- **Reviews**
  - Customers submit reviews through MVC (`AccountController.ReviewProducts` and `DanhGiaSanPham`), which call the `DanhGiaController` API.
  - Reviews are stored in `DanhGia` and linked to invoice details so only completed orders can be reviewed.

- **Loyalty system**
  - Points earned and spent are tracked in `LichSuTichDiem`.
  - `QuyDoiDiem` defines ratios, and `UseDiemTich` logic ensures valid usage (not exceeding available points and capping discounts) before applying to orders.

---

## Admin Features / Chức năng dành cho quản trị viên

- **Dashboard and statistics**
  - `AdminController`, `ThongKeController` (MVC) and corresponding API controllers provide overviews of orders, revenue, customers, and product performance.
  - Charts rendered with Chart.js based on aggregated data from `EFThongKeRepository` and related repositories.

- **Order administration**
  - `QuanLyHoaDonController` (MVC) uses `HoaDonController` API endpoints to list, filter, and update order statuses.

- **Catalog and promotion management**
  - Controllers like `LoaiSPController`, `TacGiaController`, `QuanLyKMController`, and `VouchersController` provide CRUD UI for categories, authors, promotions, and vouchers.

- **User and role management**
  - `NhanVienController`, `KhachHangController`, `VaiTroController`, and `QuanLyNguoiDungController` (API + MVC) manage employees, customers, and roles.
  - Password reset and change flows are implemented via `EFQuanLyNguoiDungRepository` and surfaced in the MVC `AccountController` (`ForgotPassword`, `ResetPassword`, `ChangePassword`).

---

## Installation Guide / Hướng dẫn cài đặt

1. **Prerequisites**
   - .NET 9 SDK installed.
   - SQL Server instance available.

2. **Clone the repository**

   ```bash
   git clone <this-repo-url>
   cd QuanLy_Nha_Sach
   ```

3. **Configure the database**
   - Create a SQL Server database (e.g. `QuanLyNhaSach`).
   - In the API project (`DoAnCoSo_QuanLyNhaSach`), add an `appsettings.json` with a `ConnectionStrings:DefaultConnection` pointing to your database.
   - Run EF Core migrations (from the API project directory):

   ```bash
   dotnet ef database update
   ```

4. **Configure mail and VNPay (optional but recommended)**
   - In the same `appsettings.json`, add a `MailSettings` section compatible with `MailSettings` (`Server`, `Port`, `SenderName`, `SenderEmail`, `UserName`, `Password`).
   - Update VNPay settings in `CheckOutController` (`vnp_TmnCode`, `vnp_HashSecret`, return URL) to your sandbox/production values if needed.

5. **Run the projects**
   - Start the API project:

   ```bash
   cd DoAnCoSo_QuanLyNhaSach
   dotnet run
   ```

   - In a second terminal, start the MVC project:

   ```bash
   cd ../ViewQLNS
   dotnet run
   ```

   - By default, the API is configured for `https://localhost:7270`, and the MVC frontend for `https://localhost:5001` (as referenced in CORS and `HttpClient` base addresses).

---

## Configuration / Cấu hình

- **`appsettings.json` (API project)**
  - `ConnectionStrings:DefaultConnection`: SQL Server connection string used by `ApplicationDbContext`.
  - `MailSettings`: configuration bound to `MailSettings` class and used by `EFMailRepository` for SMTP settings.

- **CORS**
  - Configured in `Program.cs` under the `_allowSpecificOrigins` policy to allow the MVC origin (`https://localhost:5001`) to call the API.

- **Swagger**
  - Enabled in development in `Program.cs` via `AddSwaggerGen` and `UseSwaggerUI` for quick API inspection and testing.

---

## Author / Tác giả

- **Project name / Tên dự án**: Quản Lý Nhà Sách  
- **Role / Vai trò**: Full‑stack / backend‑focused implementation in ASP.NET Core and EF Core.
