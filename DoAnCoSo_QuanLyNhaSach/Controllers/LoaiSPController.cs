
using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoaiSPController : ControllerBase
    {
        private readonly ILoaiSPRepository _loaiSPRepository;
        private readonly ApplicationDbContext context;
        public LoaiSPController(ApplicationDbContext _context, ILoaiSPRepository loaiSPRepository)
        {
            _loaiSPRepository = loaiSPRepository;
            context = _context;
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var listLsp = await _loaiSPRepository.GetAllLoaiSP();
            return Ok(listLsp);
        }
        [Route("TimKiemLoaiSP")]
        [HttpGet]
        public async Task<IActionResult> GetAllLoaiSP(string name)
        {
            var tr = context.LoaiSPs.Where(v => v.Ten.Contains(name)).ToList();
            return Ok(tr);
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var lsp = await _loaiSPRepository.GetLoaiSPById(id);
            if (lsp == null) return BadRequest();
            return Ok(lsp);
        }
        [Route("save")]
        [HttpPost, HttpPut]
        public async Task<IActionResult> SaveLoaiSP(LoaiSPRequest lsp)
        {
            if (lsp == null) return BadRequest();
            var loaiSP = await _loaiSPRepository.SaveLoaiSP(lsp);
            return Ok(loaiSP);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteLoaiSP(Guid id)
        {
            var loaiSP = await _loaiSPRepository.DeleteLoaiSP(id);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetLoaiSpTheoCha(Guid id)
        {
            // Lấy danh sách các LoaiSPCha
            var listLoaiSpTheoCha = await context.LoaiSPs
              .Where(lsp => lsp.IDLoaiSPCha == id)
              .ToListAsync();
            if (listLoaiSpTheoCha == null)
            {
                return BadRequest();
            }
            return Ok(listLoaiSpTheoCha);
        }
        [HttpPost]
        public async Task<IActionResult> AddLoaiSPCha(Guid idLoaiSPCha, string ten, int trangthai)
        {
            var tr = _loaiSPRepository.AddSpCha(idLoaiSPCha, ten, trangthai);
            if (tr == null) return BadRequest();
            return Ok(tr);
        }
        [HttpDelete("DeletePermanentlyLoaiSanPhamCon{id}")]
        public async Task<IActionResult> DeletePermanentlyLoaiSP(Guid id)
        {
            var loaiSP = await _loaiSPRepository.GetLoaiSPById(id);
            if (loaiSP == null)
            {
                return NotFound();
            }
            await _loaiSPRepository.DeletepermanentlyLoaiSPCon(id);
            return NoContent();
        }

    }
}