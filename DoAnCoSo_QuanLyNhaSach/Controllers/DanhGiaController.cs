
using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhGiaController : ControllerBase
    {
        private readonly IDanhGiaRepository _danhGiaRepository;
        public DanhGiaController(IDanhGiaRepository danhGiaRepository)
        {
            _danhGiaRepository = danhGiaRepository;
        }
        [HttpGet("getbyIdSp/{idsp}")]
        public async Task<IActionResult> GetByIdSp(Guid idsp)
        {
            var result = await _danhGiaRepository.GetDanhGiaByIdSanPham(idsp);
            return Ok(result);
        }
        [HttpGet("getbyIdBt/{idbt}")]
        public async Task<IActionResult> GetByIdBt(Guid idbt)
        {
            var result = await _danhGiaRepository.GetDanhGiaByIdBthe(idbt);
            return Ok(result);
        }
        [HttpGet("getDaDanhGia/{idkh}")]
        public async Task<IActionResult> GetHDCTDaDanhGia(Guid idkh)
        {
            var result = await _danhGiaRepository.GetHDCTDaDanhGia(idkh);
            return Ok(result);
        }
        [HttpGet("getChuaDanhGia/{idkh}")]
        public async Task<IActionResult> GetHDCTChuaDanhGia(Guid idkh)
        {
            var result = await _danhGiaRepository.GetHDCTChuaDanhGia(idkh);
            return Ok(result);
        }
        [HttpPost("save")]
        public async Task<IActionResult> SaveDanhGia(DanhGia dg)
        {
            var result = await _danhGiaRepository.SaveDanhGia(dg);
            return Ok(result);
        }
        [HttpPost("anDanhGia")]
        public async Task<IActionResult> AnDanhGia(Guid id)
        {
            var result = await _danhGiaRepository.AnDanhGia(id);
            return Ok(result);
        }
        [HttpPut]
        public bool UpdateDanhGia(Guid idCTHD, int soSao, string? binhLuan)
        {
            return _danhGiaRepository.UpdateDanhGia(idCTHD,soSao,binhLuan);
        }
    }
}
