
using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;
using Microsoft.AspNetCore.Mvc;

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChiTietHoaDonController : ControllerBase
    {
        private readonly IChiTietHoaDonRepository _idchiTietHoaDon;

        public ChiTietHoaDonController(IChiTietHoaDonRepository chiTietHoaDonRepository)
        {
            _idchiTietHoaDon = chiTietHoaDonRepository;
        }
        [HttpGet]
        public List<ChiTietHoaDon> getAll()
        {
            return _idchiTietHoaDon.GetAllCTHoaDon();
        }
        [HttpGet("getByIdHD/{idhd}")]
        public async Task<IActionResult> GetById(Guid idhd)
        {
            var lsp = await _idchiTietHoaDon.GetHDCTByIdHD(idhd);
            if (lsp == null) return NotFound();
            return Ok(lsp);
        }
        [HttpPost("saveHDCT")]
        public async Task<IActionResult> Save(HoaDonChiTietRequest request)
        {
            if (request == null) return BadRequest();
            var hdct = await _idchiTietHoaDon.SaveCTHoaDon(request);
            if(hdct == true) return Ok();
            else return BadRequest();
        }
        [HttpPost("UpdateSL")]
        public async Task<IActionResult> UpdateSL(Guid id, int sl)
        {
            var hdct = await _idchiTietHoaDon.UpdateSL(id,sl);
            if( hdct == true) return Ok();
            return BadRequest();
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteLoaiSP(Guid id)
        {
            var loaiSP = await _idchiTietHoaDon.DeleteCTHoaDon(id);
            return Ok();
        }
    }
}
