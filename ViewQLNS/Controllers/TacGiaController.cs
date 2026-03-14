using System.Net;
using System.Text;
using DoAnCoSo_QuanLyNhaSach.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ViewQLNS.PhanTrang;

namespace ViewQLNS.Controllers
{
    public class TacGiaController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationDbContext dBContext;
        public TacGiaController(ApplicationDbContext applicationDbContext)
        {
            _httpClient = new HttpClient();
            dBContext = applicationDbContext;
            _httpClient.BaseAddress = new Uri("https://localhost:7270/api/");
        }
        // GET: ChatLieuController
        public int PageSize = 8;

        public async Task<IActionResult> Show(int ProductPage = 1)
        {
            try
            {
                string apiUrl = $"https://localhost:7270/api/TacGia/GetAllTacGia";
                var response = await _httpClient.GetAsync(apiUrl);
                string apiData = await response.Content.ReadAsStringAsync();

                // Log hoặc kiểm tra nội dung phản hồi
                if (!response.IsSuccessStatusCode)
                {
                    // Log lỗi nếu API trả về mã trạng thái không thành công
                    Console.WriteLine($"API Error: {response.StatusCode}, Content: {apiData}");
                    return Redirect("https://localhost:5001/");
                }

                if (string.IsNullOrWhiteSpace(apiData))
                {
                    // Log lỗi nếu phản hồi rỗng
                    Console.WriteLine("API returned empty response.");
                    return Redirect("https://localhost:5001/");
                }

                // Thử giải mã JSON
                try
                {
                    var users = JsonConvert.DeserializeObject<List<TacGia>>(apiData);
                    return View(new PhanTrangTacGia
                    {
                        listNv = users.Skip((ProductPage - 1) * PageSize).Take(PageSize),
                        PagingInfo = new PagingInfo
                        {
                            ItemsPerPage = PageSize,
                            CurrentPage = ProductPage,
                            TotalItems = users.Count()
                        }
                    });
                }
                catch (JsonReaderException ex)
                {
                    // Log lỗi nếu JSON không hợp lệ
                    Console.WriteLine($"JSON Parsing Error: {ex.Message}, Content: {apiData}");
                    return Redirect("https://localhost:5001/");
                }

            }
            catch { return Redirect("https://localhost:5001/"); }
        }

        [HttpGet]
        public async Task<IActionResult> SearchTheoTen(string? Ten, int ProductPage = 1)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Ten))
                {
                    ViewData["SearchError"] = "Vui lòng nhập tên để tìm kiếm";
                    return RedirectToAction("Show");
                }
                string apiUrl = $"https://localhost:7270/api/TacGia/TimKiemTacGia?name={Ten}";
                var response = await _httpClient.GetAsync(apiUrl);
                string apiData = await response.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<TacGia>>(apiData);
                if (users.Count == 0)
                {
                    ViewData["SearchError"] = "Không tìm thấy kết quả phù hợp";
                }
                return View("Show", new PhanTrangTacGia
                {
                    listNv = users
                             .Skip((ProductPage - 1) * PageSize).Take(PageSize),
                    PagingInfo = new PagingInfo
                    {
                        ItemsPerPage = PageSize,
                        CurrentPage = ProductPage,
                        TotalItems = users.Count()
                    }
                });
            }
            catch { return Redirect("https://localhost:5001/"); }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TacGia tacGia)
        {

            try
            {
                tacGia.TrangThai = 1;
                string apiUrl = $"https://localhost:7270/api/TacGia/ThemTacGia?ten={tacGia.Ten}";
                var reponsen = await _httpClient.PostAsync(apiUrl, null);
                if (reponsen.IsSuccessStatusCode)
                {
                    return RedirectToAction("Show");
                }
                else if (reponsen.StatusCode == HttpStatusCode.BadRequest)
                {
                    ViewBag.ErrorMessage = "Chất liệu này đã có trong danh sách";
                    return View();
                }
                return View(tacGia);
            }
            catch
            {
                return Redirect("https://localhost:5001/");
            }

        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            string apiUrl = $"https://localhost:7270/api/TacGia/GetTacGiaById?id={id}";
            var response = await _httpClient.GetAsync(apiUrl);
            string apiData = await response.Content.ReadAsStringAsync();

            var user = JsonConvert.DeserializeObject<TacGia>(apiData);
            return View(user);
        }
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            string apiUrl = $"https://localhost:7270/api/TacGia/GetTacGiaById?id={id}";
            var response = _httpClient.GetAsync(apiUrl).Result;
            var apiData = response.Content.ReadAsStringAsync().Result;
            var user = JsonConvert.DeserializeObject<TacGia>(apiData);
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, TacGia nv)
        {
            try
            {
                nv.TrangThai = 1;
                string apiUrl = $"https://localhost:7270/api/TacGia/{id}?ten={nv.Ten}";
                var content = new StringContent(JsonConvert.SerializeObject(nv), Encoding.UTF8, "application/json");
                var reponsen = await _httpClient.PutAsync(apiUrl, content);

                if (reponsen.IsSuccessStatusCode)
                {
                    return RedirectToAction("Show");
                }
                else if (reponsen.StatusCode == HttpStatusCode.BadRequest)
                {
                    ViewBag.ErrorMessage = "Chất liệu này đã có trong danh sách";
                    return View();
                }
                return View(nv);
            }
            catch { return Redirect("https://localhost:5001/"); }

        }
        public async Task<IActionResult> Delete(Guid id)
        {
            string apiUrl = $"https://localhost:7270/api/TacGia/{id}";
            var reposen = await _httpClient.DeleteAsync(apiUrl);
            if (reposen.IsSuccessStatusCode)
            {
                return RedirectToAction("Show");
            }
            return RedirectToAction("Show");
        }
        public async Task<IActionResult> Sua(Guid id)
        {
            try
            {
                var timkiem = dBContext.TacGias.FirstOrDefault(x => x.ID == id);
                if (timkiem != null)
                {
                    timkiem.TrangThai = timkiem.TrangThai == 0 ? 1 : 0;
                    dBContext.TacGias.Update(timkiem);
                    dBContext.SaveChanges();
                    return RedirectToAction("Show");
                }
                else
                {
                    return View();
                }
            }
            catch 
            {

                return Redirect("https://localhost:5001/");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Next(int ProductPage = 1)
        {
            ProductPage++;
            return await Show(ProductPage);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Previous(int ProductPage = 1)
        {
            ProductPage--;
            return await Show(ProductPage);
        }
    }
}
