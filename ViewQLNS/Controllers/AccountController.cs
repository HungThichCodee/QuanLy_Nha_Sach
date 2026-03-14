using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using System.Net.Http;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;
using System.Text;

namespace ViewQLNS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly HttpClient _httpClient;

        public AccountController(ILogger<AccountController> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
        }
        [HttpGet]
        public IActionResult Login(string actionName)
        {
            try
            {
                TempData["ActionName"] = actionName;
                return View();
            }
            catch
            {
                TempData["ActionName"] = "Index";
                return View();
            }
        }
        [HttpPost]
        public async Task<ActionResult> Login(string login, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ thông tin đăng nhập.";
                    return View();
                }
                if (login.Contains('@'))
                {
                    login = login.Replace("@", "%40");
                }
                HttpResponseMessage response = _httpClient.GetAsync(_httpClient.BaseAddress + $"QuanLyNguoiDung/DangNhap?lg={login}&password={password}").Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    HttpContext.Session.SetString("LoginInfor", result);
                    var user = JsonConvert.DeserializeObject<LoginViewModel>(result);
                    if (user.vaiTro == 1)
                    {

                        string actionName = TempData["ActionName"]?.ToString();

                        return RedirectToAction("Index", "TrangChu");
                    }
                    else return RedirectToAction("HomePageAdmin", "Admin");
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    ViewBag.ErrorMessage = "Bạn không có quyền truy cập vào tài khoản này.";
                    return View();
                }
                else
                {
                    ViewBag.ErrorMessage = "Email hoặc password không chính xác.";
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(KhachHangViewModel khachHang)
        {
            try
            {
                khachHang.Id = Guid.NewGuid();
                khachHang.DiemTich = 0;
                khachHang.TrangThai = 1;
                HttpResponseMessage response = _httpClient.PostAsJsonAsync(_httpClient.BaseAddress + $"QuanLyNguoiDung/DangKyKhachHang", khachHang).Result;
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Tài khoản đã được đăng ký thành công!";
                    //return RedirectToAction("Login", new { actionName = "Index" });
                    return View("RegisterSuccess");
                }
                ViewBag.ErrorMessage = "Tài khoản đã được đăng ký với email hoặc số điện thoại này!";
                return View();
            }
            catch
            {
                return View();
            }
        }
        [HttpGet]
        public IActionResult Profile()
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session != null)
                {
                    LoginViewModel loginViewModel = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    //LoginViewModel loginViewModel = JsonConvert.DeserializeObject<LoginViewModel>(loginInfor);
                    var response = _httpClient.GetAsync(_httpClient.BaseAddress + $"KhachHang/GetById?id={loginViewModel.Id}").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        loginViewModel.DiemTich = JsonConvert.DeserializeObject<KhachHang>(response.Content.ReadAsStringAsync().Result).DiemTich;
                        return View(loginViewModel);
                    }
                    else
                    {
                        return View(loginViewModel);
                    }
                }
                return Redirect("https://localhost:5001/");
            }
            catch
            {
                return Redirect("https://localhost:5001/");
            }

        }
        [HttpPut]
        public ActionResult UpdateProfile(string ten, string email, string sdt, int? gioitinh, DateTime? ngaysinh, string? diachi)
        {
            try
            {
                if (ten == null || email == null)
                {
                    return Json(new { success = false, message = "Không được để trống thông tin" });
                }
                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(email);
                if (!match.Success)
                {
                    return Json(new { success = false, message = "Email sai" });
                }
                if (Regex.Match(sdt, @"^(\+[0-9])$").Success)
                {
                    return Json(new { success = false, message = "Số điện thoại sai sai" });
                }
                var session = HttpContext.Session.GetString("LoginInfor");
                LoginViewModel khachhang = new LoginViewModel();
                khachhang.Id = JsonConvert.DeserializeObject<LoginViewModel>(session).Id;
                khachhang.Ten = ten;
                khachhang.Email = email;
                khachhang.SDT = sdt;
                khachhang.GioiTinh = gioitinh;
                khachhang.NgaySinh = ngaysinh;
                khachhang.DiaChi = diachi;
                khachhang.DiemTich = JsonConvert.DeserializeObject<LoginViewModel>(session).DiemTich;
                khachhang.vaiTro = JsonConvert.DeserializeObject<LoginViewModel>(session).vaiTro;
                khachhang.IsAccountLocked = JsonConvert.DeserializeObject<LoginViewModel>(session).IsAccountLocked;
                khachhang.Message = "lmao";
                var response = _httpClient.PutAsJsonAsync(_httpClient.BaseAddress + "QuanLyNguoiDung/UpdateProfile1", khachhang).Result;
                if (response.IsSuccessStatusCode)
                {
                    HttpContext.Session.Remove("LoginInfor");
                    HttpContext.Session.SetString("LoginInfor", response.Content.ReadAsStringAsync().Result);
                    return Json(new { success = true, message = "Cập nhật thông tin cá nhân thành công" });
                }
                else
                {
                    return Json(new { success = false, message = "Cập nhật thông tin cá nhân thất bại" });
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Cập nhật thông tin cá nhân thất bại" });
            }

        }
        public IActionResult PurchaseOrder()
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session != null)
                {
                    LoginViewModel loginViewModel = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    List<DonMuaViewModel> donMuaViewModels = new List<DonMuaViewModel>();
                    //HttpResponseMessage responseDonMua = _httpClient.GetAsync(_httpClient.BaseAddress + $"LichSuTichDiem/GetAllDonMua?IDkhachHang={loginViewModel.Id}").Result;
                    //if (responseDonMua.IsSuccessStatusCode)
                    //{
                    //    donMuaViewModels = JsonConvert.DeserializeObject<List<DonMuaViewModel>>(responseDonMua.Content.ReadAsStringAsync().Result);
                    //}
                    return View("PurchaseOrder", donMuaViewModels);
                }
                else
                {
                    return Redirect("https://localhost:5001/");
                }
            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }
        }
        public IActionResult PurchaseOrderDetail(Guid idHoaDon)
        {
            try
            {
                List<DonMuaChiTietViewModel> DonMuaCT = new List<DonMuaChiTietViewModel>();
                HttpResponseMessage responseDonMuaCT = _httpClient.GetAsync(_httpClient.BaseAddress + $"LichSuTichDiem/GetAllDonMuaChiTiet?idHoaDon={idHoaDon}").Result;
                if (responseDonMuaCT.IsSuccessStatusCode)
                {
                    DonMuaCT = JsonConvert.DeserializeObject<List<DonMuaChiTietViewModel>>(responseDonMuaCT.Content.ReadAsStringAsync().Result);
                }
                return View("PurchaseOrderDetail", DonMuaCT);
            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }

        }
        public IActionResult LichSuTieuDiemTichDiem()
        {
            return View();
        }
        public IActionResult LichSuTieuDiemTichDiembyuser(HoaDon danhGiaCTHDView, int page, int pageSize)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                LoginViewModel loginViewModel = JsonConvert.DeserializeObject<LoginViewModel>(session);
                List<LichSuTichDiemTieuDiemViewModel> listLSTD = new List<LichSuTichDiemTieuDiemViewModel>();
                List<LichSuTichDiemTieuDiemViewModel> listLSTDFN = new List<LichSuTichDiemTieuDiemViewModel>();
                HttpResponseMessage responseDonMua = _httpClient.GetAsync(_httpClient.BaseAddress + $"LichSuTichDiem/GetALLLichSuTichDiembyIdUser?IDkhachHang={loginViewModel.Id}").Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    listLSTD = JsonConvert.DeserializeObject<List<LichSuTichDiemTieuDiemViewModel>>(responseDonMua.Content.ReadAsStringAsync().Result);
                    listLSTD = listLSTD.OrderBy(p => p.TrangThaiLSTD).ToList();
                    listLSTD = listLSTD.Where(p => p.Diem > 0).ToList();
                    //foreach (var item in listLSTD)
                    //{
                    //    item.Ngaytao1 = item.NgayTao.ToString("dd/MM/yyyy");
                    //    item.Ngaythanhtoan1 = item.NgayThanhToan != null ? item.NgayThanhToan.Value.ToString("dd/MM/yyyy") : null;
                    //    item.Ngaynhanhang1 = item.NgayNhanHang != null ? item.NgayNhanHang.Value.ToString("dd/MM/yyyy") : null;
                    //}
                    if (danhGiaCTHDView.TrangThaiGiaoHang != 2 && danhGiaCTHDView.TrangThaiGiaoHang != null)
                    {
                        if (danhGiaCTHDView.TrangThaiGiaoHang == 0)
                        {
                            List<LichSuTichDiemTieuDiemViewModel> listLSTD1 = new List<LichSuTichDiemTieuDiemViewModel>();
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 0).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 3 && p.TrangThaiGiaoHang == 5).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 3 && p.TrangThaiGiaoHang == 4).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                        }
                        else
                        {
                            List<LichSuTichDiemTieuDiemViewModel> listLSTD1 = new List<LichSuTichDiemTieuDiemViewModel>();
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 6).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 9).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 4).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 5).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 2 && p.TrangThaiGiaoHang == 7).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                            listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 4 && p.TrangThaiGiaoHang == 5).ToList();
                            foreach (var item in listLSTD1)
                            {
                                listLSTDFN.Add(item);
                            }
                        }
                        listLSTDFN = listLSTDFN.OrderBy(p => p.TrangThaiLSTD).ToList();
                        listLSTDFN = listLSTDFN.OrderBy(p => p.NgayTao).ToList();
                        var model = listLSTDFN.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                        return Json(new
                        {
                            data = model,
                            total = listLSTDFN.Count,
                            status = true
                        });
                    }
                    else
                    {
                        List<LichSuTichDiemTieuDiemViewModel> listLSTD1 = new List<LichSuTichDiemTieuDiemViewModel>();
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 0).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 3 && p.TrangThaiGiaoHang == 4).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 3 && p.TrangThaiGiaoHang == 5).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 6).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 9).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 4).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 1 && p.TrangThaiGiaoHang == 5).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 2 && p.TrangThaiGiaoHang == 7).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTD1 = listLSTD.Where(p => p.TrangThaiLSTD == 4 && p.TrangThaiGiaoHang == 5).ToList();
                        foreach (var item in listLSTD1)
                        {
                            listLSTDFN.Add(item);
                        }
                        listLSTDFN = listLSTDFN.OrderBy(p => p.TrangThaiLSTD).ToList();
                        listLSTDFN = listLSTDFN.OrderBy(p => p.NgayTao).ToList();
                        var model = listLSTDFN.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                        return Json(new
                        {
                            data = model,
                            total = listLSTDFN.Count,
                            status = true
                        });
                    }
                }
                else return Json(new { status = false });

            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }

        }
        public IActionResult ReviewProducts(Guid idCTHD)
        {
            try
            {
                ChiTietHoaDonDanhGiaViewModel hdctDanhGia = new ChiTietHoaDonDanhGiaViewModel();
                HttpResponseMessage responseDonMuaCT = _httpClient.GetAsync(_httpClient.BaseAddress + $"LichSuTichDiem/GetCTHDDANHGIA?idhdct={idCTHD}").Result;
                if (responseDonMuaCT.IsSuccessStatusCode)
                {
                    hdctDanhGia = JsonConvert.DeserializeObject<ChiTietHoaDonDanhGiaViewModel>(responseDonMuaCT.Content.ReadAsStringAsync().Result);
                }
                return View("ReviewProducts", hdctDanhGia);
            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }

        }
        [HttpPost]
        public IActionResult ChangePassword(string newPassword, string oldPassword)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                ChangePasswordRequest request = new ChangePasswordRequest();
                request.ID = JsonConvert.DeserializeObject<LoginViewModel>(session).Id;
                request.NewPassword = newPassword;
                request.OldPassword = oldPassword;
                var response = _httpClient.PutAsJsonAsync(_httpClient.BaseAddress + "QuanLyNguoiDung/ChangePassword", request).Result;
                HttpContext.Session.Remove("LoginInfor");
                if (response.IsSuccessStatusCode) return RedirectToAction("Login", new { actionName = "Index" });
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }
        public IActionResult DanhGiaSanPham([FromBody] DanhGiaCTHDViewModel danhGiaCTHDView)
        {
            try
            {
                if (danhGiaCTHDView.danhgia == "")
                {
                    danhGiaCTHDView.danhgia = "Người dùng này không để lại bình luận";
                }

                HttpResponseMessage responseDonMuaCT = _httpClient.PutAsync(_httpClient.BaseAddress + $"DanhGia?idCTHD={danhGiaCTHDView.idCTHD}&soSao={danhGiaCTHDView.soSao}&binhLuan={danhGiaCTHDView.danhgia}", null).Result;


                if (responseDonMuaCT.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrderDetail", "Account", new { idHoaDon = danhGiaCTHDView.idHD });
                }

                return RedirectToAction("PurchaseOrderDetail", "Account", new { idHoaDon = danhGiaCTHDView.idHD });
            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }

        }
        public IActionResult HuyDonHang(Guid idHoaDon)
        {
            try
            {
                HttpResponseMessage responseDonMua = _httpClient.PutAsync(_httpClient.BaseAddress + $"HoaDon?idhoadon={idHoaDon}&trangthai=8", null).Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrder");
                }
                return RedirectToAction("PurchaseOrder");
            }
            catch (Exception)
            {
                return RedirectToAction("PurchaseOrder");
            }

        }
        public IActionResult HoanTacHuyDonHang(Guid idHoaDon)
        {
            try
            {
                HttpResponseMessage responseDonMua = _httpClient.PutAsync(_httpClient.BaseAddress + $"HoaDon?idhoadon={idHoaDon}&trangthai=2", null).Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrder");
                }
                return RedirectToAction("PurchaseOrder");
            }
            catch (Exception)
            {
                return RedirectToAction("PurchaseOrder");
            }

        }
        public IActionResult DoiTraHang(Guid idHoaDon)
        {
            try
            {
                HttpResponseMessage responseDonMua = _httpClient.PutAsync(_httpClient.BaseAddress + $"HoaDon?idhoadon={idHoaDon}&trangthai=9", null).Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrder");
                }
                return RedirectToAction("PurchaseOrder");
            }
            catch (Exception)
            {
                return RedirectToAction("PurchaseOrder");
            }

        }
        public IActionResult HoanTacDoiTraHang(Guid idHoaDon)
        {
            try
            {
                HttpResponseMessage responseDonMua = _httpClient.PutAsync(_httpClient.BaseAddress + $"HoaDon?idhoadon={idHoaDon}&trangthai=6", null).Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrder");
                }
                return RedirectToAction("PurchaseOrder");

            }
            catch (Exception)
            {
                return RedirectToAction("PurchaseOrder");
            }

        }
        public IActionResult XacNhanGHTC(Guid idHoaDon)
        {
            try
            {
                HttpResponseMessage responseDonMua = _httpClient.PutAsync(_httpClient.BaseAddress + $"HoaDon?idhoadon={idHoaDon}&trangthai=6", null).Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    RedirectToAction("PurchaseOrderDetail", idHoaDon);
                }
                return RedirectToAction("PurchaseOrder");
            }
            catch
            {
                return RedirectToAction("PurchaseOrder");
            }
        }
        public IActionResult GetHoaDonByTrangThai(HoaDon danhGiaCTHDView, int page, int pageSize, string Search)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                LoginViewModel loginViewModel = JsonConvert.DeserializeObject<LoginViewModel>(session);
                List<DonMuaViewModel> donMuaViewModels = new List<DonMuaViewModel>();
                HttpResponseMessage responseDonMua = _httpClient.GetAsync(_httpClient.BaseAddress + $"LichSuTichDiem/GetAllDonMua?IDkhachHang={loginViewModel.Id}").Result;
                if (responseDonMua.IsSuccessStatusCode)
                {
                    donMuaViewModels = JsonConvert.DeserializeObject<List<DonMuaViewModel>>(responseDonMua.Content.ReadAsStringAsync().Result);
                    donMuaViewModels = donMuaViewModels.OrderByDescending(p => p.NgayTao).ToList();

                    foreach (var item in donMuaViewModels)
                    {
                        item.Ngaytao1 = item.NgayTao.ToString("dd/MM/yyyy");
                        item.Ngaythanhtoan1 = item.NgayThanhToan != null ? item.NgayThanhToan.Value.ToString("dd/MM/yyyy") : null;
                        item.Ngaynhanhang1 = item.NgayNhanHang != null ? item.NgayNhanHang.Value.ToString("dd/MM/yyyy") : null;
                    }
                    if (Search != null)
                    {
                        donMuaViewModels = donMuaViewModels.Where(p => p.MaHD.ToLower().Contains(Search.ToLower())).ToList();
                    }
                    if (danhGiaCTHDView.TrangThaiGiaoHang != 0 && danhGiaCTHDView.TrangThaiGiaoHang != null)
                    {
                        if (danhGiaCTHDView.TrangThaiGiaoHang == 5)
                        {
                            donMuaViewModels = donMuaViewModels.Where(p => p.TrangThaiGiaoHang == 4 || p.TrangThaiGiaoHang == 5 || p.TrangThaiGiaoHang == 9).ToList();
                        }
                        else if (danhGiaCTHDView.TrangThaiGiaoHang == 2)
                        {
                            donMuaViewModels = donMuaViewModels.Where(p => p.TrangThaiGiaoHang == 2 || p.TrangThaiGiaoHang == 8).ToList();
                        }
                        else
                        {
                            donMuaViewModels = donMuaViewModels.Where(p => p.TrangThaiGiaoHang == danhGiaCTHDView.TrangThaiGiaoHang).ToList();
                        }
                        var model = donMuaViewModels.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                        return Json(new
                        {
                            data = model,
                            total = donMuaViewModels.Count,
                            status = true
                        });
                    }
                    else
                    {
                        var model = donMuaViewModels.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                        return Json(new
                        {
                            data = model,
                            total = donMuaViewModels.Count,
                            status = true
                        });
                    }
                }
                else return Json(new { status = false });
            }
            catch
            {
                return Json(new { status = false });
            }
        }

        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "TrangChu");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            HttpContext.Session.Remove("LoginInfor");
            return View();
        }
        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            try
            {
                var khachHang = JsonConvert.DeserializeObject<KhachHangViewModel>(_httpClient.GetAsync(_httpClient.BaseAddress + "KhachHang/GetKhachHangByEmail?email=" + email).Result.Content.ReadAsStringAsync().Result);
                if (khachHang.Id != null)
                {
                    string ma = Guid.NewGuid().ToString().Substring(0, 5);
                    MailData mailData = new MailData() { EmailToId = email, EmailToName = email, EmailSubject = "Mã xác nhận", EmailBody = "Mã xác nhận: " + ma };
                    HttpResponseMessage response = _httpClient.PostAsJsonAsync(_httpClient.BaseAddress + "Mail/SendMail", mailData).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        HttpContext.Session.SetString("ForgotPassword", khachHang.Id + ":" + ma);
                        return RedirectToAction("SubmitForgotPassword");
                    }
                    else return BadRequest();
                }
                else return BadRequest("Không tìm thấy email");
            }
            catch
            {
                return BadRequest();
            }
        }
        [HttpGet]
        public IActionResult SubmitForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SubmitForgotPassword(string code)
        {
            try
            {
                string[] submit = HttpContext.Session.GetString("ForgotPassword").Split(":");
                if (code == submit[1])
                {
                    return RedirectToAction("ChangeForgotPassword");
                }
                else return BadRequest("Mã không hợp lệ");
            }
            catch
            {
                return BadRequest("Mã không hợp lệ");
            }
        }
        [HttpGet]
        public IActionResult ChangeForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangeForgotPassword(string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(password))
                {
                    ViewData["PasswordError"] = "Mật khẩu không được bỏ trống";
                    return View();
                }
                else if (password.Length < 8)
                {
                    ViewData["PasswordError"] = "Mật khẩu phải lớn hơn 8 ký tự";
                    return View();
                }

                if (string.IsNullOrEmpty(confirmPassword))
                {
                    ViewData["ConfirmPasswordError"] = "Xác nhận mật khẩu không được bỏ trống";
                    return View();
                }
                else if (password != confirmPassword)
                {
                    ViewData["ConfirmPasswordError"] = "Mật khẩu và xác nhận mật khẩu không khớp";
                    return View();
                }

                if (password == confirmPassword)
                {
                    string[] submit = HttpContext.Session.GetString("ForgotPassword").Split(":");
                    KhachHangViewModel khachHang = new KhachHangViewModel() { Id = new Guid(submit[0]), Password = password };
                    HttpResponseMessage response = _httpClient.GetAsync(_httpClient.BaseAddress + "KhachHang/ChangeForgotPassword?id=" + khachHang.Id + "&password=" + khachHang.Password).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Login", new { actionName = "Index" });
                    }
                    else
                    {
                        ViewData["ErrorMessage"] = "Không thể đặt lại mật khẩu. Vui lòng kiểm tra lại thông tin.";
                        return View();
                    }
                }
                else
                {
                    ViewData["ErrorMessage"] = "Không thể đặt lại mật khẩu. Vui lòng kiểm tra lại thông tin.";
                    return View();
                }
            }
            catch
            {
                ViewData["ConfirmPasswordError"] = "Error";
                return View();
            }
        }


        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            try
            {
                // Kiểm tra email và chuyển đến trang ResetPassword nếu email hợp lệ
                if (!string.IsNullOrEmpty(email))
                {
                    ResetPasswordRequest request = new ResetPasswordRequest
                    {
                        Email = email
                    };
                    return View(request);
                }
                else
                {
                    // Xử lý khi email không hợp lệ
                    TempData["Message"] = "Invalid email.";
                    return RedirectToAction("Login", new { actionNam = "Index" });
                }
            }
            catch
            {
                TempData["Message"] = "Invalid email.";
                return RedirectToAction("Login", new { actionNam = "Index" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Validate password and confirm password match
                    if (request.Password != request.ConfirmPassword)
                    {
                        ModelState.AddModelError("", "Passwords do not match");
                        return View("ResetPassword");
                    }

                    // Implement the code to save the new password in your QuanLyNguoiDungService
                    string apiUrl = "https://localhost:7095/api/QuanLyNguoiDung/ResetPassword";
                    var response = await _httpClient.PostAsync(apiUrl, new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json"));
                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Message"] = "Password reset successfully";
                        return RedirectToAction("Login", new { actionNam = "Index" });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể đặt lại mật khẩu");
                    }
                }

                return View("ResetPassword");
            }
            catch
            {
                return View("ResetPassword");
            }
        }

    }
}