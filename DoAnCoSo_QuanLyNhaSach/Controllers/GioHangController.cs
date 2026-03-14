
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GioHangController : ControllerBase
    {
        private readonly IGioHangRepository gioHangRepository;
        public GioHangController(IGioHangRepository _gioHangRepository)
        {
            gioHangRepository = _gioHangRepository;
        }
        // GET: api/<GioHangController>
        [HttpGet]
        public List<GioHang> Get()
        {
            return gioHangRepository.GetAll();
        }

        // GET api/<GioHangController>/5
        [HttpGet("{id}")]
        public GioHang Get(Guid id)
        {
            return gioHangRepository.GetById(id);
        }


        // POST api/<GioHangController>
        [HttpPost]
        public bool Post(Guid IdKhachHang, DateTime ngaytao)
        {
            return gioHangRepository.Add(IdKhachHang, ngaytao);
        }

        // PUT api/<GioHangController>/5
        [HttpPut("{id}")]
        public bool Put(Guid id, DateTime ngaytao)
        {
            var gioHang = gioHangRepository.GetById(id);
            if (gioHang != null)
            {
                return gioHangRepository    .Update(gioHang.IDKhachHang, ngaytao);
            }
            else
            {
                return false;
            }
        }

        // DELETE api/<GioHangController>/5
        [HttpDelete("{id}")]
        public bool Delete(Guid id)
        {
            var gioHang = gioHangRepository.GetById(id);
            if (gioHang != null)
            {
                return gioHangRepository.Delete(gioHang.IDKhachHang);
            }
            else
            {
                return false;
            }
        }
        [HttpDelete("Deletebyid")]
        public async Task<bool> Deletebyidctsp(Guid idctsp, Guid idNguoiDung)
        {
            return await gioHangRepository.DeleteCartbyIDCTSP(idctsp, idNguoiDung);
        }
        [HttpPut("UpdateCart")]
        public async Task<bool> UpdateCart(Guid idctsp, int soluong, Guid idNguoiDung)
        {
            return await gioHangRepository.UpdateCart(idctsp, soluong, idNguoiDung);
        }
        [HttpGet("GetCart")]
        public GioHangViewModel GetCart(string request)
        {
            var lst = JsonConvert.DeserializeObject<List<GioHangRequest>>(request); 
            return gioHangRepository.GetCart(lst);
        }
        [HttpGet("GetCartLogin")]
        public GioHangViewModel GetCartLogin(string idNguoiDung)
        {
            return gioHangRepository.GetCartLogin(idNguoiDung);
        }
        [HttpPost("AddCart")]
        public async Task<bool> AddCart(ChiTietGioHang chiTietGioHang)
        {
            return await gioHangRepository.AddCart(chiTietGioHang);
        }
    }
}
