using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Account;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;

namespace ViewQLNS.Controllers
{
    public class TrangChuController : Controller
    {
        private readonly HttpClient _httpClient;
        public TrangChuController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
        }
        
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách danh mục từ API
            var listLoaiSP = await _httpClient.GetFromJsonAsync<List<LoaiSP>>("LoaiSP/getAll");

            // Lưu danh sách danh mục vào ViewData
            ViewData["listLoaiSP"] = listLoaiSP;

            // lam start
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
                        return View(cout);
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


        [HttpGet("/TrangChu/FilterSPHome/{index}")]
        public async Task<IActionResult> FilterSPHome(string index)
        {

            var lstsp = await _httpClient.GetFromJsonAsync<List<HomeProductViewModel>>("SanPham/getAllSPTrangChu");
            lstsp = lstsp.Where(c => c.GiaGoc != 0).ToList();
            // Lấy sản phẩm mới nhất
            var loai = Convert.ToInt32(index);
            if(loai == 1)
            {
                lstsp = lstsp.OrderByDescending(c => c.NgayTao).Take(8).ToList();
            }else if(loai == 2) // Lấy sản phẩm bán chạy
            {
                lstsp = lstsp.OrderByDescending(c=> c.SLBan).Take(8).ToList();
            }
            else // Sp có điểm đánh giá cao nhất
            {
                lstsp = lstsp.OrderByDescending(c => c.SoSao).Take(8).ToList();
            }
            return Json( new { data = lstsp});
        }


        // thêm mới controller từ đây trở xuống

        [HttpGet("/TrangChu/Search/{keyword}")]
        public async Task<IActionResult> Search(string keyword)
        {
            try
            {
                // Lấy danh sách sản phẩm từ API
                var listsanPham = await _httpClient.GetFromJsonAsync<List<SanPhamBanHang>>("SanPham/getAllSPBanHang");

                // Lọc sản phẩm có giá gốc và chứa từ khóa
                var distinctResult = listsanPham
                    .Where(c => c.GiaGoc != 0 && c.Ten.ToLower().Contains(keyword.Trim().ToLower()))
                    .Distinct()
                    .Take(10) // Lấy tối đa 10 sản phẩm
                    .ToList();

                return Json(new { data = distinctResult });
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần (khuyến nghị thêm logging)
                Console.WriteLine($"Lỗi khi tìm kiếm: {ex.Message}");
                return RedirectToAction("Index", "TrangChu");
            }
        }


        [HttpGet("/TrangChu/ShowSPDetail/{idsp}")]
        public async Task<IActionResult> ShowSPDetail(string idsp)
        {
            var sP = await _httpClient.GetFromJsonAsync<ChiTietSanPhamBanHang>($"SanPham/getChiTietSPBHById/{idsp}");
            return PartialView("_SanPhamDetail", sP);
        }


        [HttpGet("/TrangChu/FilterSPDanhMucCha/{loaiSPChaId}")]
        public async Task<IActionResult> FilterSPDanhMucCha(string loaiSPChaId)
        {
            try
            {
                // Kiểm tra đầu vào
                if (string.IsNullOrEmpty(loaiSPChaId) || !Guid.TryParse(loaiSPChaId, out var parentCategoryId))
                {
                    return Json(new { status = false, message = "ID danh mục cha không hợp lệ" });
                }

                // Lấy danh sách danh mục từ API
                var loaiSPResponse = await _httpClient.GetAsync("LoaiSP/getAll");
                if (!loaiSPResponse.IsSuccessStatusCode)
                {
                    return Json(new { status = false, message = "Lỗi khi lấy danh sách danh mục" });
                }

                var loaiSPList = JsonConvert.DeserializeObject<List<LoaiSP>>(await loaiSPResponse.Content.ReadAsStringAsync());
                if (loaiSPList == null || !loaiSPList.Any())
                {
                    return Json(new { status = false, message = "Không tìm thấy danh mục nào" });
                }

                // Tìm danh mục cha
                var parentCategory = loaiSPList.FirstOrDefault(c => c.ID == parentCategoryId && c.IDLoaiSPCha == null);
                if (parentCategory == null)
                {
                    return Json(new { status = false, message = "Không tìm thấy danh mục cha" });
                }

                // Lấy danh sách tên của danh mục con và danh mục cha
                var categoryNames = loaiSPList
                    .Where(c => c.IDLoaiSPCha == parentCategoryId || c.ID == parentCategoryId)
                    .Select(c => c.Ten)
                    .ToList();

                // Lấy danh sách sản phẩm từ API
                var sanPhamResponse = await _httpClient.GetAsync("SanPham/getAll");
                if (!sanPhamResponse.IsSuccessStatusCode)
                {
                    return Json(new { status = false, message = "Lỗi khi lấy danh sách sản phẩm" });
                }

                var lstSanpham = JsonConvert.DeserializeObject<List<SanPhamViewModel>>(await sanPhamResponse.Content.ReadAsStringAsync());
                if (lstSanpham == null || !lstSanpham.Any())
                {
                    return Json(new { status = false, message = "Không tìm thấy sản phẩm nào" });
                }

                // Lọc và chuyển đổi sản phẩm sang HomeProductViewModel
                var filteredProducts = lstSanpham
                    .Where(p => categoryNames.Contains(p.LoaiSP) && p.TrangThaiCTSP == 1 && p.GiaGoc != 0)
                    .Select(p => new HomeProductViewModel
                    {
                        Id = p.ID,
                        Ten = p.Ten,
                        Anh = p.Image,
                        GiaBan = p.GiaBan,
                        GiaGoc = p.GiaGoc,
                        KhuyenMai = p.GiaTriKM,
                        SLBan = 0, // Không có SLBan trong SanPhamViewModel, đặt mặc định là 0
                        IdCTSP = p.IdChiTietSanPham,
                        NgayTao = p.NgayTao,
                        SoSao = p.soSao
                    })
                    .OrderByDescending(p => p.NgayTao)
                    .Take(8)
                    .ToList();

                // Ghi log số lượng sản phẩm
                Console.WriteLine($"Số sản phẩm sau khi lọc cho danh mục {parentCategory.Ten}: {filteredProducts.Count}");

                return Json(new { data = filteredProducts });
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
                Console.WriteLine($"Lỗi trong FilterSPHome: {ex.Message}");
                return Json(new { status = false, message = "Đã xảy ra lỗi khi xử lý yêu cầu" });
            }
        }



        // gọi api email để sử dụng gửi email
        [HttpPost("/TrangChu/SendMail")]
        public async Task<IActionResult> SendMail(MailData mailData)
        {
            try
            {
                // Gọi API gửi email
                var response = await _httpClient.PostAsJsonAsync("Mail/SendMail", mailData);
                if (response.IsSuccessStatusCode)
                {
                    return Json(new { status = true, message = "Email đã được gửi thành công." });
                }
                else
                {
                    return Json(new { status = false, message = "Lỗi khi gửi email." });
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần
                Console.WriteLine($"Lỗi khi gửi email: {ex.Message}");
                return Json(new { status = false, message = "Đã xảy ra lỗi khi gửi email." });
            }
        }

    }
}
