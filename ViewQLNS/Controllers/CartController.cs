using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace ViewQLNS.Controllers
{
    public class CartController : Controller
    {
        //private readonly ILogger<CartController> _logger;
        private readonly HttpClient _httpClient;

        public CartController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
        }

        #region Cart
        [HttpGet]
        public async Task<IActionResult> ShoppingCart()
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                //Không đăng nhập
                if (String.IsNullOrEmpty(session))
                {

                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        var response = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCartLogin?idNguoiDung=" + loginInfor.Id);
                        if (response.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response.Content.ReadAsStringAsync().Result);
                            TempData["TongTien"] = temp.TongTien.ToString();
                            TempData["ListBienThe"] = JsonConvert.SerializeObject(temp.GioHangs);
                            int cout = temp.GioHangs.Sum(c => c.SoLuong);
                            TempData["SoLuong"] = cout.ToString();
                            TempData["TrangThai"] = "true";
                            TempData["Quantity"] = temp.GioHangs.Sum(x => x.SoLuong).ToString();
                            return View(temp.GioHangs);
                        }
                        else return BadRequest();
                    }
                    else
                    {
                        TempData["SoLuong"] = "0";
                        return View(new List<GioHangRequest>());
                    }
                }
            }
            catch
            {
                return View(new List<GioHangRequest>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> CheckCart()
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (String.IsNullOrEmpty(session))
                {
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        var response = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCartLogin?idNguoiDung=" + loginInfor.Id);
                        if (response.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response.Content.ReadAsStringAsync().Result);
                            return Json(temp.GioHangs);
                        }
                        else return BadRequest();
                    }
                    else
                    {
                        return View(new List<GioHangRequest>());
                    }
                }
            }
            catch
            {
                return View(new List<GioHangRequest>());
            }
        }
        [HttpGet]
        public ActionResult DeleteFromCart(Guid id)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session == null)
                {
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        var response = _httpClient.DeleteAsync(_httpClient.BaseAddress + $"GioHang/Deletebyid?idctsp={id}&idNguoiDung={loginInfor.Id}").Result;
                        if (response.IsSuccessStatusCode) return RedirectToAction("ShoppingCart");
                        else return RedirectToAction("ShoppingCart");
                    }
                    else return RedirectToAction("ShoppingCart");
                }
            }
            catch
            {
                return RedirectToAction("ShoppingCart");
            }
        }
        [HttpPost]
        public ActionResult AddToCart(string id, int? sl)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session == null)
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập để thêm vào giỏ hàng", redirectUrl = Url.Action("Login", "Account") });
                }
                else
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        var chiTietGioHang = new ChiTietGioHang() { ID = Guid.NewGuid(), SoLuong = (sl != null) ? sl.Value : 1, IDCTSP = new Guid(id), IDNguoiDung = loginInfor.Id };
                        var response = _httpClient.PostAsJsonAsync(_httpClient.BaseAddress + "GioHang/AddCart", chiTietGioHang).Result;

                        if (response.IsSuccessStatusCode) return Json(new { success = true, message = "Thêm vào giỏ hàng thành công" });
                        else return Json(new { success = false, message = "Thêm vào giỏ hàng thất bại" });
                    }
                    else return Json(new { success = false, message = "Chỉ khách hàng mới thêm được vào giỏ hàng" });
                }
            }
            catch
            {
                return Json(new { success = false, message = "Thêm vào giỏ hàng thất bại" });
            }
        }
        [HttpPost]
        public IActionResult UpdateCart(List<string> dssl)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session == null)
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập để cập nhật giỏ hàng", redirectUrl = Url.Action("Login", "Account") });
                }
                else
                {
                    int cout = 0;
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        foreach (var item in dssl)
                        {
                            Guid id = Guid.Parse(item.Substring(0, 36));
                            int sl = Convert.ToInt32(item.Substring(36, item.Length - 36));
                            var response = _httpClient.PutAsync(_httpClient.BaseAddress + $"GioHang/UpdateCart?idctsp={id}&soluong={sl}&idNguoiDung={loginInfor.Id}", null).Result;
                        }
                        var responses1 = _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCartLogin?idNguoiDung=" + loginInfor.Id).Result;
                        var temp1 = JsonConvert.DeserializeObject<GioHangViewModel>(responses1.Content.ReadAsStringAsync().Result);
                        TempData["TongTien"] = temp1.TongTien.ToString();
                        cout = temp1.GioHangs.Sum(x => x.SoLuong);
                        TempData["SoLuong"] = cout.ToString();
                        TempData["ListBienThe"] = JsonConvert.SerializeObject(temp1.GioHangs);

                        // Trả về tổng tiền cùng với dữ liệu giỏ hàng
                        return Json(new
                        {
                            success = true,
                            message = "Cập nhật giỏ hàng thành công",
                            data = temp1.GioHangs,
                            tongTien = temp1.TongTien, // Thêm tổng tiền vào phản hồi
                            cout
                        });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Chỉ khách hàng mới thêm được vào giỏ hàng" });
                    }
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Cập nhật giỏ hàng thất bại" });
            }
        }
        [HttpPost]
        public ActionResult BuyNow(string id, int soLuong)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (session == null)
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập để mua hàng", redirectUrl = Url.Action("Login", "Account") });
                }
                else
                {
                    HttpResponseMessage response = _httpClient.GetAsync(_httpClient.BaseAddress + $"SanPham/GetChiTietSanPhamByID?id=" + id).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                        if (loginInfor.vaiTro == 1)
                        {
                            var chiTietGioHang = new ChiTietGioHang() { ID = Guid.NewGuid(), SoLuong = (soLuong != null) ? soLuong : 1, IDCTSP = new Guid(id), IDNguoiDung = loginInfor.Id };
                            var response1 = _httpClient.PostAsJsonAsync(_httpClient.BaseAddress + "GioHang/AddCart", chiTietGioHang).Result;
                            if (response1.IsSuccessStatusCode) return Json(new { success = true, message = "Thêm vào giỏ hàng thành công" });
                            else return Json(new { success = false, message = "Thêm vào giỏ hàng thất bại" });
                        }
                        else return Json(new { success = false, message = "Chỉ khách hàng mới thêm được vào giỏ hàng" });
                    }
                    else return Json(new { success = false, message = "Mua hàng thất bại" });
                }
            }
            catch
            {
                return Json(new { success = false, message = "Mua hàng thất bại" });
            }
        }
        #endregion
    }

}