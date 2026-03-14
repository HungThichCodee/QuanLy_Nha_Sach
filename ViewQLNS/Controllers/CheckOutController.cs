using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using Microsoft.AspNetCore.Mvc;

using Newtonsoft.Json;
using ViewQLNS.Models.VNPay;
using System.Security.Claims;
using NuGet.Protocol.Plugins;
using Microsoft.AspNetCore.Identity;
using ViewQLNS.Repositories;

namespace ViewQLNS.Controllers
{
    public class CheckOutController : Controller
    {
        private readonly ILogger<CheckOutController> _logger;
        private readonly HttpClient _httpClient;
        private readonly IEmailSender _emailSender;
        private readonly ApplicationDbContext _context;

        public CheckOutController(ILogger<CheckOutController> logger, IEmailSender emailSender, ApplicationDbContext context)
        {
            _logger = logger;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
            _emailSender = emailSender;
            _context = context;
        }

        [HttpGet]
        public JsonResult UseDiemTich(int diem, string id, int tongTien)
        {
            try
            {
                var response = _httpClient.GetAsync(_httpClient.BaseAddress + $"QuanLyNguoiDung/UseDiemTich?diem={diem}&id={id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    var soTienGiam = Convert.ToInt32(response.Content.ReadAsStringAsync().Result);
                    if (soTienGiam <= (tongTien / 5))
                    {
                        return Json(new { SoTienGiam = soTienGiam, TrangThai = true });
                    }
                    else
                    {
                        return Json(new { Loi = "Số tiền giảm khi sử dụng điểm phải nhỏ hơn 20% giá trị đơn hàng", TrangThai = false });
                    }
                }
                else return Json(new { Loi = "Không kết nối được với server", TrangThai = false });
            }
            catch
            {
                return Json(new { Loi = "Không kết nối được với server", TrangThai = false });
            }
        }
        [HttpGet]
        public IActionResult CheckOut()
        {
            return View();
        }


        [HttpPost]
        public string Order(HoaDonViewModel hoaDon)
        {
            try
            {
                List<ChiTietHoaDonViewModel> lstChiTietHoaDon = new List<ChiTietHoaDonViewModel>();
                string temp = TempData.Peek("ListBienThe") as string;
                string trangThai = TempData.Peek("TrangThai") as string;
                foreach (var item in JsonConvert.DeserializeObject<List<GioHangRequest>>(temp))
                {
                    ChiTietHoaDonViewModel chiTietHoaDon = new ChiTietHoaDonViewModel();
                    chiTietHoaDon.IDChiTietSanPham = item.IDChiTietSanPham;
                    chiTietHoaDon.SoLuong = item.SoLuong;
                    chiTietHoaDon.DonGia = item.DonGia.Value;
                    lstChiTietHoaDon.Add(chiTietHoaDon);
                }
                hoaDon.ChiTietHoaDons = lstChiTietHoaDon;
                hoaDon.TrangThai = Convert.ToBoolean(trangThai);
                Guid? idNguoiDung = null;
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session != null)
                {
                    hoaDon.IDNguoiDung = JsonConvert.DeserializeObject<LoginViewModel>(session).Id;
                    idNguoiDung = hoaDon.IDNguoiDung;
                }
                TempData.Remove("TongTien");
                TempData.Remove("Quantity");
                if (hoaDon.PhuongThucThanhToan == "COD")
                {
                    HttpResponseMessage response = _httpClient.PostAsJsonAsync("HoaDon", hoaDon).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        TempData["CheckOutSuccess"] = response.Content.ReadAsStringAsync().Result;
                        // Xóa giỏ hàng cho người dùng đăng nhập
                        if (hoaDon.IDNguoiDung != null)
                        {
                            var deleteResp = _httpClient.DeleteAsync($"ChiTietGioHang/XoaToanBoTheoNguoiDung?id={hoaDon.IDNguoiDung}").Result;
                            if (!deleteResp.IsSuccessStatusCode)
                            {
                                Console.WriteLine("❌ Xóa giỏ hàng thất bại!");
                            }
                        }
                        // Xóa cookie giỏ hàng cho người dùng khách
                        if (!hoaDon.TrangThai) Response.Cookies.Delete("Cart");
                        TempData["SoLuong"] = "0";
                        string receiver = null;
                        if (hoaDon.IDNguoiDung != null)
                        {
                            var khachHang = _context.KhachHangs.FirstOrDefault(kh => kh.IDKhachHang == hoaDon.IDNguoiDung);
                            if (khachHang != null)
                            {
                                receiver = khachHang.Email;
                            }
                        }
                        var subject = "Nhà sách HHD: Đặt hàng thành công";
                        var message = "Nhà sách HHD thông báo: Đặt hàng thành công, trải nghiệm dịch vụ nhé.";
                        var pttt = "Thanh toán khi nhận hàng";
                        var tongtien = hoaDon.TongTien.ToString("n0") + " VNĐ";
                        _emailSender.SendEmailAsync(receiver, subject, message, pttt, tongtien);
                        return "https://localhost:5001/CheckOut/CheckOutSuccess";
                    }
                    else return "";
                }
                else if (hoaDon.PhuongThucThanhToan == "VNPay")
                {
                    TempData["HoaDon"] = JsonConvert.SerializeObject(hoaDon);
                    string vnp_Returnurl = "https://localhost:5001/CheckOut/PaymentCallBack";
                    string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
                    string vnp_TmnCode = "35USYO35";
                    string vnp_HashSecret = "MKFMBHZJ92LLP2VQ46VUHLTJCBT3XU7T";
                    string ipAddr = HttpContext.Connection.RemoteIpAddress?.ToString();
                    OrderInfo order = new OrderInfo();
                    order.OrderId = DateTime.Now.Ticks;
                    order.Amount = hoaDon.TongTien;
                    order.Status = "0";
                    order.CreatedDate = DateTime.Now;
                    VnPayLibrary vnpay = new VnPayLibrary();
                    vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
                    vnpay.AddRequestData("vnp_Command", "pay");
                    vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
                    vnpay.AddRequestData("vnp_Amount", (order.Amount * 100).ToString());
                    vnpay.AddRequestData("vnp_CreateDate", order.CreatedDate.ToString("yyyyMMddHHmmss"));
                    vnpay.AddRequestData("vnp_CurrCode", "VND");
                    vnpay.AddRequestData("vnp_IpAddr", ipAddr);
                    vnpay.AddRequestData("vnp_Locale", "vn");
                    vnpay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang:" + order.OrderId);
                    vnpay.AddRequestData("vnp_OrderType", "other");
                    vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
                    vnpay.AddRequestData("vnp_TxnRef", order.OrderId.ToString());
                    string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
                    return paymentUrl;
                }
                else return "";
            }
            catch
            {
                return "https://localhost:5001/CheckOut/CheckOutSuccess";
            }
        }

        [HttpGet]
        public IActionResult PaymentCallBack()
        {
            try
            {
                if (Request.Query.Count > 0)
                {
                    string vnp_HashSecret = "MKFMBHZJ92LLP2VQ46VUHLTJCBT3XU7T";
                    var vnpayData = Request.Query;
                    VnPayLibrary vnpay = new VnPayLibrary();
                    foreach (var s in vnpayData)
                    {
                        if (!string.IsNullOrEmpty(s.Key) && s.Key.StartsWith("vnp_"))
                        {
                            vnpay.AddResponseData(s.Key, vnpayData[s.Key]);
                        }
                    }
                    long orderId = Convert.ToInt64(vnpay.GetResponseData("vnp_TxnRef"));
                    long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
                    string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                    string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                    String vnp_SecureHash = Request.Query["vnp_SecureHash"];
                    String TerminalID = Request.Query["vnp_TmnCode"];
                    long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;
                    String bankCode = Request.Query["vnp_BankCode"];
                    bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);
                    if (checkSignature)
                    {
                        if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                        {
                            TempData.Remove("TongTien");
                            TempData.Remove("Quantity");
                            var hoaDon = JsonConvert.DeserializeObject<HoaDonViewModel>(TempData["HoaDon"].ToString());
                            hoaDon.NgayThanhToan = DateTime.Now;
                            HttpResponseMessage response = _httpClient.PostAsJsonAsync("HoaDon", hoaDon).Result;
                            if (response.IsSuccessStatusCode)
                            {
                                TempData["CheckOutSuccess"] = response.Content.ReadAsStringAsync().Result;
                                // Xóa giỏ hàng cho người dùng đăng nhập
                                if (hoaDon.IDNguoiDung != null)
                                {
                                    var deleteResp = _httpClient.DeleteAsync($"ChiTietGioHang/XoaToanBoTheoNguoiDung?id={hoaDon.IDNguoiDung}").Result;
                                    if (!deleteResp.IsSuccessStatusCode)
                                    {
                                        Console.WriteLine("❌ Xóa giỏ hàng thất bại!");
                                    }
                                }
                                // Xóa cookie giỏ hàng cho người dùng khách
                                if (!hoaDon.TrangThai) Response.Cookies.Delete("Cart");
                                TempData["SoLuong"] = "0";
                                string receiver = null;
                                if (hoaDon.IDNguoiDung != null)
                                {
                                    var khachHang = _context.KhachHangs.FirstOrDefault(kh => kh.IDKhachHang == hoaDon.IDNguoiDung);
                                    if (khachHang != null)
                                    {
                                        receiver = khachHang.Email;
                                    }
                                }
                                var subject = "Nhà sách HHD: Đặt hàng thành công";
                                var message = "Nhà sách HHD thông báo: Đặt hàng thành công, trải nghiệm dịch vụ nhé.";
                                var pttt = "Thanh toán VNPay";
                                var tongtien = hoaDon.TongTien.ToString("n0") + " VNĐ";
                                _emailSender.SendEmailAsync(receiver, subject, message, pttt, tongtien);
                                return RedirectToAction("CheckOutSuccess");
                            }
                            else return BadRequest();
                        }
                        else
                        {
                            return BadRequest();
                        }
                    }
                    else
                    {
                        return BadRequest();
                    }
                }
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }


        [HttpGet]
        public IActionResult CheckOutSuccess()
        {
            try
            {
                var donMua = JsonConvert.DeserializeObject<DonMuaSuccessViewModel>(TempData.Peek("CheckOutSuccess") as string);
                var temp = HttpContext.Session.GetString("LoginInfor");
                if (temp != null && donMua != null)
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(temp);
                    loginInfor.DiemTich -= donMua.DiemSuDung;
                    HttpContext.Session.SetString("LoginInfor", JsonConvert.SerializeObject(loginInfor));
                }

                return View(donMua);
            }
            catch
            {
                return View(new DonMuaSuccessViewModel());
            }
        }
        [HttpGet]
        public async Task<JsonResult> UseVoucher(string ma, int tongTien)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "Voucher/GetVoucherByMa?ma=" + ma);
                if (response.IsSuccessStatusCode)
                {
                    var voucher = JsonConvert.DeserializeObject<Voucher>(await response.Content.ReadAsStringAsync());
                    if (voucher != null)
                    {
                        if (voucher.NgayKetThuc > DateTime.Now && voucher.NgayApDung < DateTime.Now)
                        {
                            if (voucher.SoLuong > 0)
                            {
                                if (voucher.SoTienCan < tongTien)
                                {
                                    return Json(new { HinhThuc = voucher.HinhThucGiamGia, GiaTri = voucher.GiaTri, TrangThai = true });
                                }
                                else
                                {
                                    return Json(new { Loi = "Voucher chưa đạt đủ điều kiện: Tổng tiền sản phẩm lớn hơn " + voucher.SoTienCan.ToString("n0") + " VNĐ", TrangThai = false });
                                }
                            }
                            else
                            {
                                return Json(new { Loi = "Voucher đã sử dụng hết", TrangThai = false });
                            }
                        }
                        else
                        {
                            return Json(new { Loi = "Mã voucher hết hạn", TrangThai = false });
                        }
                    }
                    else
                    {
                        return Json(new { Loi = "Không tìm thấy voucher", TrangThai = false });
                    }
                }
                else return Json(new { HinhThuc = false, GiaTri = 0 });
            }
            catch
            {
                return Json(new { HinhThuc = false, GiaTri = 0 });
            }
        }
        [HttpGet]
        public JsonResult GetAllVoucherByTien(int tongTien)
        {
            try
            {
                var response = _httpClient.GetAsync("Voucher/GetAllVoucherByTien?tongTien=" + tongTien).Result;
                if (response.IsSuccessStatusCode)
                {
                    var lst = JsonConvert.DeserializeObject<List<Voucher>>(response.Content.ReadAsStringAsync().Result);
                    return Json(new { TrangThai = true, KetQua = lst });
                }
                else return Json(new { TrangThai = false });
            }
            catch
            {
                return Json(new { TrangThai = false });
            }
        }

    }
}