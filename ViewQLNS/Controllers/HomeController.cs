
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ViewQLNS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
        }
        public async Task<IActionResult> Index()
        {
            // lam start
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (String.IsNullOrEmpty(session))
                {
                    List<GioHangRequest> lstGioHang = new List<GioHangRequest>();
                    if (Request.Cookies["Cart"] != null)
                    {
                        lstGioHang = JsonConvert.DeserializeObject<List<GioHangRequest>>(Request.Cookies["Cart"]);
                    }
                    // laam them
                    int cout = lstGioHang.Sum(c => c.SoLuong);
                    TempData["SoLuong"] = cout.ToString();

                    if (Request.Cookies["Cart"] != null)
                    {
                        var response = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCart?request=" + Request.Cookies["Cart"]);
                        if (response.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response.Content.ReadAsStringAsync().Result);


                            // lam end

                            TempData["TrangThai"] = "false";
                            return View(temp.GioHangs);
                        }
                        else return BadRequest();
                    }
                    else
                    {
                        TempData["TongTien"] = "0";
                        return View(new List<GioHangRequest>());
                    }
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


                            // lam them
                            int cout = temp.GioHangs.Sum(c => c.SoLuong);

                            TempData["SoLuong"] = cout.ToString();
                            // lam end
                            TempData["TrangThai"] = "true";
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
                TempData["TongTien"] = "0";
                return View(new List<GioHangRequest>());
            }
        }



        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult AboutUs()
        {
            return View();
        }


        public IActionResult ProductDetail()
        {
            return View();
        }



        [HttpPost]
        public JsonResult ShowProduct(FilterData filter)
        {
            try
            {
                HttpResponseMessage response = _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/getAll").Result;

                List<SanPhamViewModel> lstSanpham = new List<SanPhamViewModel>();
                if (response.IsSuccessStatusCode)
                {
                    lstSanpham = JsonConvert.DeserializeObject<List<SanPhamViewModel>>(response.Content.ReadAsStringAsync().Result);
                    //
                    List<SanPhamViewModel> lstSanphamfn = new List<SanPhamViewModel>();
                    //price-filter
                    if (filter.priceRange != null && filter.priceRange.Count > 0 && !filter.priceRange.Contains("all"))
                    {
                        foreach (var item in filter.priceRange)
                        {
                            if (item == "1")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan < 100000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }
                            else if (item == "2")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan >= 100000 && p.GiaBan < 200000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }
                            else if (item == "3")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan >= 200000 && p.GiaBan < 300000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }
                            else if (item == "4")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan >= 300000 && p.GiaBan < 400000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }
                            else if (item == "5")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan >= 400000 && p.GiaBan < 500000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }
                            else if (item == "6")
                            {
                                foreach (var x in lstSanpham.Where(p => p.GiaBan > 500000 && p.TrangThaiCTSP == 1).ToList())
                                {
                                    lstSanphamfn.Add(x);
                                }
                            }

                        }
                    }
                    else
                    {
                        lstSanphamfn = lstSanpham;
                    }
                    //loaiSP-filter
                    List<SanPhamViewModel> lsttam = new List<SanPhamViewModel>();
                    List<SanPhamViewModel> lsttam1 = new List<SanPhamViewModel>();
                    if (filter.loaiSP != null && filter.loaiSP.Count > 0)
                    {
                        foreach (var x in filter.loaiSP)
                        {
                            lsttam = lstSanphamfn.Where(p => p.LoaiSP == x).ToList();
                            foreach (var item in lsttam)
                            {
                                if (lsttam1.FirstOrDefault(p => p.ID == item.ID) == null)
                                {
                                    lsttam1.Add(item);
                                }
                            }
                        }
                        lstSanphamfn = lsttam1;
                    }
                    //Search
                    if (filter.search != null)
                    {
                        lstSanphamfn = lstSanphamfn.Where(p => p.Ten.ToLower().Contains(filter.search.ToLower())).ToList();
                    }

                    List<SanPhamViewModel> lstcotam = new List<SanPhamViewModel>();
                    List<SanPhamViewModel> lstcotam1 = new List<SanPhamViewModel>();

                    //tìm sản phẩm theo tác giả
                    if (filter.tacgia != null && filter.tacgia.Count > 0)
                    {
                        lstSanphamfn = lstSanphamfn.Where(p => p.IDTaGia.HasValue && filter.tacgia.Contains(p.IDTaGia.Value)).ToList();
                    }
                    //sort
                    if (filter.sortSP != null)
                    {
                        if (filter.sortSP == "2")
                        {
                            lstSanphamfn = lstSanphamfn.OrderBy(p => p.GiaBan).ToList();
                        }
                        else if (filter.sortSP == "3")
                        {
                            lstSanphamfn = lstSanphamfn.OrderByDescending(p => p.GiaBan).ToList();
                        }
                        else if (filter.sortSP == "4")
                        {
                            lstSanphamfn = lstSanphamfn.OrderBy(p => p.GiaBan).ToList();
                        }
                        else if (filter.sortSP == "5")
                        {
                            lstSanphamfn = lstSanphamfn.OrderByDescending(p => p.GiaBan).ToList();
                        }
                        else if (filter.sortSP == "6")
                        {
                            lstSanphamfn = lstSanphamfn.OrderBy(p => p.NgayTao.Value).ToList();
                        }
                        else if (filter.sortSP == "7")
                        {
                            lstSanphamfn = lstSanphamfn.OrderByDescending(p => p.NgayTao.Value).ToList();
                        }
                        else if (filter.sortSP == "9")
                        {
                            lstSanphamfn = lstSanphamfn.OrderByDescending(p => p.SoLuong).ToList();
                        }
                    }


                    List<SanPhamViewModel> lstSanPhamfnR = new List<SanPhamViewModel>();
                    foreach (var item in lstSanphamfn)
                    {
                        if (item.TrangThaiCTSP == 1)
                        {
                            if (lstSanPhamfnR.FirstOrDefault(p => p.ID == item.ID) == null)
                            {
                                lstSanPhamfnR.Add(item);
                            }
                        }
                        else
                        {
                            SanPhamViewModel sanPhamViewModel = lstSanpham.FirstOrDefault(p => p.ID == item.ID && p.TrangThaiCTSP == 1);
                            if (sanPhamViewModel != null)
                            {
                                if (lstSanPhamfnR.FirstOrDefault(p => p.ID == sanPhamViewModel.ID) == null)
                                {
                                    lstSanPhamfnR.Add(sanPhamViewModel);
                                }
                            }
                        }
                    }
                    //

                    var model = lstSanPhamfnR.Skip((filter.page - 1) * filter.pageSize).Take(filter.pageSize).ToList();
                    return Json(new
                    {
                        data = model,
                        total = lstSanPhamfnR.Count,
                        status = true
                    });
                }
                else return Json(new { status = false });
            }
            catch
            {
                return Json(new { status = false });
            }
        }



        [HttpGet]
        public IActionResult Shop()
        {
            HttpResponseMessage responseLoaiSP = _httpClient.GetAsync(_httpClient.BaseAddress + "LoaiSP/getAll").Result;
            if (responseLoaiSP.IsSuccessStatusCode)
            {
                ViewData["listLoaiSP"] = JsonConvert.DeserializeObject<List<LoaiSP>>(responseLoaiSP.Content.ReadAsStringAsync().Result);
            }

            HttpResponseMessage responseTacGia = _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetAlltacGia").Result;
            if (responseTacGia.IsSuccessStatusCode)
            {
                ViewData["listTacGia"] = JsonConvert.DeserializeObject<List<TacGia>>(responseTacGia.Content.ReadAsStringAsync().Result);
            }
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> ProductDetail(string idSanPham)
        { // lam start

            try
            {
                //
                var session = HttpContext.Session.GetString("LoginInfor");
                if (String.IsNullOrEmpty(session))
                {
                    List<GioHangRequest> lstGioHang = new List<GioHangRequest>();
                    if (Request.Cookies["Cart"] != null)
                    {
                        lstGioHang = JsonConvert.DeserializeObject<List<GioHangRequest>>(Request.Cookies["Cart"]);
                    }
                    // laam them
                    int cout = lstGioHang.Sum(c => c.SoLuong);
                    TempData["SoLuong"] = cout.ToString();

                    if (Request.Cookies["Cart"] != null)
                    {
                        var response1 = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCart?request=" + Request.Cookies["Cart"]);
                        if (response1.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response1.Content.ReadAsStringAsync().Result);


                            // lam end

                            TempData["TrangThai"] = "false";
                            HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetAllChiTietSanPhamHome?idSanPham=" + idSanPham);
                            var chiTietSanPham = JsonConvert.DeserializeObject<ChiTietSanPhamViewModelHome>(response.Content.ReadAsStringAsync().Result);
                            return View(chiTietSanPham);

                        }
                        else return BadRequest();
                    }
                    else
                    {
                        TempData["TongTien"] = "0";
                        HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetAllChiTietSanPhamHome?idSanPham=" + idSanPham);
                        var chiTietSanPham = JsonConvert.DeserializeObject<ChiTietSanPhamViewModelHome>(response.Content.ReadAsStringAsync().Result);
                        return View(chiTietSanPham);

                    }
                }
                else
                {
                    var loginInfor = JsonConvert.DeserializeObject<LoginViewModel>(session);
                    if (loginInfor.vaiTro == 1)
                    {
                        var response2 = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCartLogin?idNguoiDung=" + loginInfor.Id);
                        if (response2.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response2.Content.ReadAsStringAsync().Result);


                            // lam them
                            int cout = temp.GioHangs.Sum(c => c.SoLuong);

                            TempData["SoLuong"] = cout.ToString();
                            // lam end
                            TempData["TrangThai"] = "true";
                            HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetAllChiTietSanPhamHome?idSanPham=" + idSanPham);
                            var chiTietSanPham = JsonConvert.DeserializeObject<ChiTietSanPhamViewModelHome>(response.Content.ReadAsStringAsync().Result);
                            return View(chiTietSanPham);

                        }
                        else return BadRequest();
                    }
                    else
                    {
                        TempData["SoLuong"] = "0";
                        HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetAllChiTietSanPhamHome?idSanPham=" + idSanPham);
                        var chiTietSanPham = JsonConvert.DeserializeObject<ChiTietSanPhamViewModelHome>(response.Content.ReadAsStringAsync().Result);
                        return View(chiTietSanPham);

                    }

                }

                // lam end
            }
            catch (Exception)
            {
                return Redirect("https://localhost:5001/");
            }


        }


        [HttpGet]
        public async Task<IActionResult> ProductDetailFromCart(Guid idctsp)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress + "SanPham/GetIDsanPhamByIdCTSP?idctsp=" + idctsp);
                var idsanpham = JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
                return RedirectToAction("ProductDetail", "Home", new { idSanPham = idsanpham });
            }
            catch
            {
                return BadRequest();
            }
        }


        [HttpGet]
        public JsonResult ShowDanhGiabyIdSP(Guid id, int page, int pageSize)
        {
            try
            {
                HttpResponseMessage response = _httpClient.GetAsync(_httpClient.BaseAddress + $"DanhGia/getbyIdSp/{id}").Result;
                List<DanhGiaViewModel> lstDanhGiaSanpham = new List<DanhGiaViewModel>();
                if (response.IsSuccessStatusCode)
                {
                    lstDanhGiaSanpham = JsonConvert.DeserializeObject<List<DanhGiaViewModel>>(response.Content.ReadAsStringAsync().Result);
                    var model = lstDanhGiaSanpham.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                    return Json(new
                    {
                        data = model,
                        total = lstDanhGiaSanpham.Count,
                        status = true
                    });
                }
                else return Json(new { status = false });
            }
            catch
            {
                return Json(new { status = false });
            }
        }


        [HttpPost]
        public async Task<ActionResult> TongSoLuong(int? sl)
        {
            try
            {
                var session = HttpContext.Session.GetString("LoginInfor");
                if (String.IsNullOrEmpty(session))
                {
                    List<GioHangRequest> lstGioHang = new List<GioHangRequest>();
                    if (Request.Cookies["Cart"] != null)
                    {
                        lstGioHang = JsonConvert.DeserializeObject<List<GioHangRequest>>(Request.Cookies["Cart"]);

                    }
                    // laam them
                    int cout = lstGioHang.Sum(c => c.SoLuong) + sl.Value;
                    TempData["SoLuong"] = cout.ToString();

                    if (Request.Cookies["Cart"] != null)
                    {
                        var response = await _httpClient.GetAsync(_httpClient.BaseAddress + "GioHang/GetCart?request=" + Request.Cookies["Cart"]);
                        if (response.IsSuccessStatusCode)
                        {
                            var temp = JsonConvert.DeserializeObject<GioHangViewModel>(response.Content.ReadAsStringAsync().Result);
                            cout = temp.GioHangs.Sum(c => c.SoLuong) + sl.Value;
                            TempData["SoLuong"] = cout.ToString();
                            // lam end

                            return Json(new { success = true, message = "Add to cart successfully", sl = cout });
                        }
                        else return Json(new { error = true, message = "  Not Add to cart " });
                    }
                    return Json(new { success = true, message = "Add to cart successfully", sl = cout });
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
                            if (temp.GioHangs.Sum(x => x.SoLuong) == 0)
                            {
                                TempData["SoLuong"] = sl.Value.ToString();
                                return Json(new { success = true, message = "Add to cart successfully", sl = TempData["SoLuong"] });
                            }

                            // lam them
                            int cout = temp.GioHangs.Sum(c => c.SoLuong) + sl.Value;

                            TempData["SoLuong"] = cout.ToString();
                            // lam end
                            TempData["TrangThai"] = "true";
                            return Json(new { success = true, message = "Add to cart successfully", sl = cout });
                        }
                        else return BadRequest();
                    }
                    else
                    {
                        TempData["SoLuong"] = "0";
                        return Json(new { error = false, message = "  Not Add to cart " });
                    }
                }
            }
            catch
            {
                return Json(new { error = false, message = "  Not Add to cart " });
            }
        }


        public IActionResult BlogDetails()
        {
            return View();
        }


        public IActionResult Contacts()
        {
            return View();
        }


        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult ScanQRCode()
        {
            return PartialView("ScanQRCode");
        }
    }
}