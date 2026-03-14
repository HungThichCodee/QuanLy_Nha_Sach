
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.ViewModels.ThongKe;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThongKeController : ControllerBase
    {
        private readonly IThongKeRepository thongKeRepository;

        public ThongKeController(IThongKeRepository thongKeService)
        {
            thongKeRepository = thongKeService;
        }


        // GET: api/<ThongKeController>
        [HttpGet("DoanhThuTheoNgay")]
        public async Task<IActionResult> GetTotalByDay(DateTime date)
        {
            decimal total = thongKeRepository.DoanhThuNgay(date);
            return Ok(total);
        }

        // GET: api/<ThongKeController>
        [HttpGet("DoanhThuTheoThang")]
        public async Task<IActionResult> GetTotalByMonth(int month, int year)
        {
            decimal total = thongKeRepository.DoanhThuThang(month, year);
            return Ok(total);
        }

        // GET: api/<ThongKeController>
        [HttpGet("DoanhThuTheoNam")]
        public async Task<IActionResult> GetTotalByYear(int year)
        {
            decimal total = thongKeRepository.DoanhThuNam(year);
            return Ok(total);
        }
        [HttpGet("ThongKe")]
        public ThongKeViewModel ThongKe(string startDate, string endDate)
        {
            return thongKeRepository.ThongKe(startDate,endDate);
        }
        [HttpGet("ThongKeSanPham")]
        public List<ThongKeSanPham> ThongKeSanPham()
        {
            return thongKeRepository.ThongKeSanPham();
        }
    }
}
