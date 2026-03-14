
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThongKeKhachHangController : ControllerBase
    {
        private readonly IThongKeKhachHangRepository thongKeKhachHangRepository;

        public ThongKeKhachHangController(IThongKeKhachHangRepository _thongKeKhachHangRepository)
        {
            thongKeKhachHangRepository = _thongKeKhachHangRepository;
        }

        // GET: api/<ThongKeKhachHangService>
        [HttpGet("Khach-hang-moi-theo-ngay")]
        public ActionResult<int> ThongKeKhachHangMoiTheoNgay(DateTime date)
        {
            var kh = thongKeKhachHangRepository.KhachHangMoiTheoNgay(date); return Ok(kh);
        }

        // GET api/<ThongKeKhachHangService>/5
        [HttpGet("Khach-hang-cu-theo-ngay")]
        public ActionResult<int> ThongKeKhachHangCuTheoNgay(DateTime date)
        {
            var kh = thongKeKhachHangRepository.KhachHangCuTheoNgay(date); return Ok(kh);
        }

        // GET api/<ThongKeKhachHangService>/5
        [HttpGet("Khach-hang-cu/{month}/{year}")]
        public ActionResult<int> ThongKeKhachHangCuTheoThang(int month, int year)
        {
            var kh = thongKeKhachHangRepository.KhachHangCuTheoThang(month, year); return Ok(kh);
        }

        // GET api/<ThongKeKhachHangService>/5
        [HttpGet("Khach-hang-moi/{month}/{year}")]
        public ActionResult<int> ThongKeKhachHangMoiTheoThang(int month, int year)
        {
            var kh = thongKeKhachHangRepository.KhachHangMoiTheoThang(month, year); return Ok(kh);
        }

        // GET api/<ThongKeKhachHangService>/5
        [HttpGet("Khach-hang-cu/{year}")]
        public ActionResult<int> ThongKeKhachHangCuTheoNam(int year)
        {
            var kh = thongKeKhachHangRepository.KhachHangCuTheoNam(year); return Ok(kh);
        }
        // GET api/<ThongKeKhachHangService>/5
        [HttpGet("Khach-hang-moi/{year}")]
        public ActionResult<int> ThongKeKhachHangMoiTheoNam(int year)
        {
            var kh = thongKeKhachHangRepository.KhachHangMoiTheoNam(year); return Ok(kh);
        }

        [HttpGet("Tong-Khach-hang/{year}")]
        public IActionResult ThongKeKhachHangTheoNam(int year)
        {
            var kh = thongKeKhachHangRepository.TongKhachHangMuaTrongNam(year); return Ok(kh);
        }
        [HttpGet("Tong-Khach-hang/{date}")]
        public IActionResult ThongKeKhachHangTheoNgay(DateTime date)
        {
            var kh = thongKeKhachHangRepository.TongKhachHangTrongNgay(date); return Ok(kh);
        }
        [HttpGet("Tong-Khach-thang/{mont}/{year}")]
        public IActionResult ThongKeKhachHangTheoThang(int month,int year)
        {
            var kh = thongKeKhachHangRepository.TongKhachHangMuaTrongThang(month, year); return Ok(kh);
        }

    }
}
