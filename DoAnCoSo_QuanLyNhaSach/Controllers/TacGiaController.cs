
using AppAPI.IServices;
using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TacGiaController : ControllerBase
    {
        private readonly ITacGiaRepository tacGiaRepository;
        private readonly ApplicationDbContext _dbContext;
        public TacGiaController(ApplicationDbContext dbContext, ITacGiaRepository _tacGiaRepository)
        {
            tacGiaRepository = _tacGiaRepository;
            _dbContext = dbContext;
        }
       
        [HttpGet("GetAllTacGia")]
        public async Task<IActionResult> GetAllTacGia()
        {
            var cl = await tacGiaRepository.GetAllTacGia();
            return Ok(cl);
        }
        [Route("TimKiemTacGia")]
        [HttpGet]
        public List<TacGia> GetAllTacGia(string? name)
        {
            return _dbContext.TacGias.Where(v => v.Ten.Contains(name)).ToList();
        }
        [Route("GetTacGiaById")]
        [HttpGet]
        public async Task<IActionResult> GetTacGiaById(Guid id)
        {
            var cl = await tacGiaRepository.GetTacGiaById(id);
            if (cl == null) return BadRequest();
            return Ok(cl);
        }
        [HttpPost("ThemTacGia")]
        public async Task<IActionResult> Add(string ten, int trangthai)
        {

            var nv = await tacGiaRepository.AddTacGia(ten, trangthai);
            if (nv == null)
            {
                return BadRequest();
            }
            return Ok(nv);
        }

        // PUT api/<NhanVienController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, string ten, int trangthai)
        {
            var bv = await tacGiaRepository.UpdateTacGia(id, ten, trangthai);
            if (bv == null)
            {
                return BadRequest(); // Trả về BadRequest nếu tên trùng
            }

            return Ok(bv);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTacGia(Guid id)
        {
            var loaiSP = await tacGiaRepository.DeleteTacGia(id);
            return Ok(loaiSP);
        }
        
    }
}
