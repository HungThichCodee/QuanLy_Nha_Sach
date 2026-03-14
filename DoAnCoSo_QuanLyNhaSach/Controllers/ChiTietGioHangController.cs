using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChiTietGioHangController : ControllerBase
    {
        private readonly IChiTietGioHangRepository chiTietGioHangRepository;

        public ChiTietGioHangController(IChiTietGioHangRepository chiTietGioHangRepository)
        {
            this.chiTietGioHangRepository = chiTietGioHangRepository;
        }
        // GET: api/<ChiTietGioHangController>
        [HttpGet]
        public List<ChiTietGioHang> Get()
        {
            return chiTietGioHangRepository.GetAll();
        }

        // GET api/<ChiTietGioHangController>/5
        [HttpGet("{id}")]
        public ChiTietGioHang Get(Guid id)
        {
            return chiTietGioHangRepository.GetById(id);
        }

        // POST api/<ChiTietGioHangController>
        [HttpPost]
        public string Post(Guid IdBienThe, Guid IdKhachHang, int soluong)
        {
            return chiTietGioHangRepository.Add(IdBienThe, IdKhachHang, soluong);
        }

        // PUT api/<ChiTietGioHangController>/5
        [HttpPut("{id}")]
        public string Put(Guid id, Guid IdBienThe, Guid IdKhachHang, int soluong)
        {
            var chitietgiohang = chiTietGioHangRepository.GetById(id);
            if (chitietgiohang != null)
            {
                return chiTietGioHangRepository.Update(chitietgiohang.ID, IdBienThe, IdKhachHang, soluong);
            }
            else
            {
                return "";
            }
        }

        // DELETE api/<ChiTietGioHangController>/5
        [HttpDelete("{id}")]
        public bool Delete(Guid id)
        {
            var chitietgiohang = chiTietGioHangRepository.GetById(id);
            if (chitietgiohang != null)
            {
                return chiTietGioHangRepository.Delete(chitietgiohang.ID);
            }
            else
            {
                return false;
            }
        }


        // Trong ChiTietGioHangController
        [HttpDelete("XoaToanBoTheoNguoiDung")]
        public IActionResult XoaToanBoTheoNguoiDung(Guid id)
        {
            var danhSach = chiTietGioHangRepository.GetAll().Where(x => x.IDNguoiDung == id).ToList();
            foreach (var item in danhSach)
            {
                chiTietGioHangRepository.Delete(item.ID);
            }
            return Ok(new { TrangThai = true, SoLuongXoa = danhSach.Count });
        }
    }
}
