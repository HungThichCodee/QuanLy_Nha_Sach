# 📚 Dự Án Cửa Hàng Bán Sách (Bookstore Management System)
> Một dự án thương mại điện tử và quản lý cửa hàng sách toàn diện, áp dụng nghiệp vụ thực tế với kiến trúc tách biệt rõ ràng giữa Backend API và Frontend.

## 🌟 Tính Năng Nổi Bật (Highlights for Recruiters)
Dự án không chỉ dừng lại ở các chức năng CRUD cơ bản mà còn chứa đựng nhiều tính năng mang tính nghiệp vụ thực tế cao, cho thấy khả năng phân tích và xử lý logic phức tạp:
1. **Kiến Trúc Tách Biệt (Clean Architecture):** Hệ thống được chia thành 2 project riêng dẽ:
   - **Backend Web API:** Cung cấp các endpoint RESTful, dễ dàng mở rộng và tích hợp thêm các nền tảng khác như Mobile App.
   - **Frontend MVC (UI):** Tách biệt giao diện và logic xử lý, dễ dàng bảo trì.
2. **Nghiệp Vụ Bán Hàng Tại Quầy (POS System):** Bổ sung song song tính năng bán hàng Online lẫn Offline tại quầy (`BanHangTaiQuayController`), giúp đáp ứng thực tế hoạt động của một nhà sách/cửa hàng.
3. **Hệ Thống Tích Điểm & Loyalty (Khách hàng trung thành):** Tính năng tích lũy điểm khi mua hàng, có cấu hình tỷ lệ quy đổi điểm linh hoạt (`QuyDoiDiem`) để khách hàng đổi điểm lấy giảm giá.
4. **Quản Lý Khuyến Mãi & Voucher:** Áp dụng giảm giá, khuyến mãi và voucher đa dạng cho từng đơn hàng hoặc sản phẩm cụ thể.
5. **Thống Kê & Báo Cáo Chuyên Sâu:** Trang (Dashboard) thống kê đa dạng: Doanh thu, Khách hàng, Sản phẩm bán chạy (`ThongKeController`), giúp quản trị viên nắm bắt nhanh chóng tình hình kinh doanh.
6. **Bảo Mật & Tích Hợp Tiện Ích:** 
   - Mã hóa mật khẩu an toàn với thuật toán BCrypt.
   - Tích hợp hệ thống Email Server (SMTP Gmail) xử lý gửi mail thông báo.
   - Quản lý phân quyền chặt chẽ (Admin, Employee, User).

---

## 🛠️ Cấu Hình (Configuration)
Dự án được xây dựng trên nền tảng **.NET 8** (hoặc .NET 6/7) với cấu hình theo chuẩn ứng dụng enterprise:
- **Framework:** ASP.NET Core Web API & ASP.NET Core MVC.
- **Cơ sở dữ liệu:** Microsoft SQL Server.
- **ORM:** Entity Framework Core (Code First).
- **Cấu hình Connection Strings & SMTP:** Khai báo linh hoạt thông qua `appsettings.json` (được bảo vệ qua `.gitignore` khi đẩy lên GitHub).

---

## 🗄️ Mô Hình Dữ Liệu Các Bảng (Database Schema)
Sử dụng Entity Framework để xây dựng một schema Database chặt chẽ, tối ưu cho ứng dụng thương mại:

### 1. Quản Trị Người Dùng & Phân Quyền
- **KhachHang (Customers):** Chứa thông tin tài khoản người tiêu dùng, điểm tích lũy, địa chỉ.
- **NhanVien (Employees):** Quản lý nhân viên của hệ thống để thực hiện bán hàng, quản trị.
- **VaiTro (Roles):** Dùng để phân quyền (Admin, Nhân viên).

### 2. Quản Lý Sản Phẩm (Catalog)
- **SanPham (Products):** Bảng chính quản lý thông tin sách/vật phẩm.
- **LoaiSP (Categories):** Cây danh mục sản phẩm.
- **TacGia (Authors):** Quản lý tác giả của từng cuốn sách.
- **ChiTietSanPham (Product Details):** Biến thể sản phẩm với số lượng kho, mã SKU, giá bán.
- **Anh (Images):** Quản lý hình ảnh đính kèm theo từng sản phẩm.

### 3. Đơn Hàng & Giỏ Hàng
- **HoaDon (Invoices):** Lưu trữ thông tin đơn hàng, trạng thái vận chuyển, tổng tiền.
- **ChiTietHoaDon (Invoice Details):** Dữ liệu chi tiết từng mặt hàng trong một đơn hàng.
- **GioHang & ChiTietGioHang (Cart):** Quản lý phiên mua sắm đang dang dở của khách hàng.

### 4. Khuyến Mãi & Chăm Sóc Khách Hàng
- **Voucher & KhuyenMai:** Quản lý các sự kiện giảm giá.
- **LichSuTichDiem & QuyDoiDiem:** Log lịch sử thay đổi điểm thưởng và các tỷ lệ quy đổi điểm hiện hành.
- **DanhGia (Reviews):** Phản hồi và đánh giá sao từ khách hàng đối với sản phẩm đã mua.

---

## 💻 Chức Năng Chính (Core Features)
- **Quản Lý Danh Mục, Sản Phẩm, Tác Giả:** Đầy đủ CRUD, gán hình ảnh, quản lý hàng tồn kho qua Chi Tiết Sản Phẩm.
- **Giỏ Hàng & Thanh Toán Online:** Tính toán giỏ hàng, áp dụng Voucher, xử lý thanh toán (CheckOut).
- **Quản Lý Đơn Hàng:** Thay đổi trạng thái đơn hàng (Đang xử lý, Giao hàng, Hoàn tất), lịch sử đơn hàng của người dùng.
- **Hệ Thống Đánh Giá Sao & Bình Luận:** Người dùng đã mua hàng có quyền để lại nhận xét.
- **Dành cho Quản trị viên (Admin):** Bảng điều khiển (Dashboard) theo dõi các KPI (Lượt khách, Doanh thu, Đơn hàng mới), Quản lý tài khoản.