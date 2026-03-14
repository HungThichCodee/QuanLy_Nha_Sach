using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using DoAnCoSo_QuanLyNhaSach.ViewModels.BanOffline;
using DoAnCoSo_QuanLyNhaSach.ViewModels.SanPham;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoaDonController : ControllerBase
    {
        private readonly IHoaDonRepository _iHoaDonRepository;
        public HoaDonController(IHoaDonRepository hoaDonRepository)
        {
            _iHoaDonRepository = hoaDonRepository;
        }

        // GET: api/<HoaDOnController>
        [HttpGet("GetAll")]
        public List<HoaDon> Get()
        {
            return _iHoaDonRepository.GetAllHoaDon();
        }
        [HttpGet("GetById/{idhd}")]
        public HoaDon GetById(Guid idhd)
        {
            return _iHoaDonRepository.GetHoaDonById(idhd);
        }
        [HttpGet("TimKiem")]
        public List<HoaDon> TimKiemVaLoc(string ten, int? loc)
        {
            return _iHoaDonRepository.TimKiemVaLocHoaDon(ten, loc);
        }
        [HttpGet("CheckVoucher")]
        public int CheckVoucher(string ten, int tongtien)
        {
            return _iHoaDonRepository.CheckVoucher(ten, tongtien);
        }
        [HttpGet("LichSuGiaoDich")]
        public List<HoaDon> LichSuGiaoDich(Guid idNguoidung)
        {
            return _iHoaDonRepository.LichSuGiaoDich(idNguoidung);
        }
        [HttpGet("LichSuGiaoDich/{idhd}")]
        public LichSuTichDiem LichSuGiaoDichByIdHD(Guid idhd)
        {
            return _iHoaDonRepository.GetLichSuGiaoDichByIdHD(idhd);
        }
        [HttpGet("CheckLSGDHD/{idhd}")]
        public bool CheckLichSuGiaoDichHD(Guid idhd)
        {
            return _iHoaDonRepository.CheckHDHasLSGD(idhd);
        }
        [HttpGet("CheckCustomerUseVoucher")]
        public bool CheckKHUseVoucher(Guid idkh, Guid idvoucher)
        {
            return _iHoaDonRepository.CheckCusUseVoucher(idkh, idvoucher);
        }
        [HttpPost]
        public DonMuaSuccessViewModel CreateHoaDon(HoaDonViewModel hoaDon)
        {
            return _iHoaDonRepository.CreateHoaDon(hoaDon.ChiTietHoaDons, hoaDon);
        }
        [HttpPost("Offline/{idnhanvien}")]
        public bool CreateHoaDonOffline(Guid idnhanvien)
        {
            return _iHoaDonRepository.CreateHoaDonOffline(idnhanvien);
        }
        [HttpGet("GetAllHDCho")]
        public IActionResult GetAllHDCho()
        {
            var lsthdcho = _iHoaDonRepository.GetAllHDCho();
            return Ok(lsthdcho);
        }
        [HttpGet("GetHDBanHang/{idhd}")]
        public IActionResult GetHDBanHang(Guid idhd)
        {
            var lsthdcho = _iHoaDonRepository.GetHDBanHang(idhd);
            return Ok(lsthdcho);
        }
        [HttpGet("GetAllHDQly")]
        public IActionResult GetAllHDQly()
        {
            var hdql = _iHoaDonRepository.GetAllHDQly();
            return Ok(hdql);
        }
        [HttpGet("ChiTietHoaDonQL/{idhd}")]
        public IActionResult ChiTietHoaDonQL(Guid idhd)
        {
            var result = _iHoaDonRepository.GetCTHDByID(idhd);
            return Ok(result);
        }
        [HttpPut]
        public bool UpdateTrangThai(Guid idhoadon, int trangthai, Guid? idnhanvien)
        {
            return _iHoaDonRepository.UpdateTrangThaiGiaoHang(idhoadon, trangthai, idnhanvien);
        }

        [HttpPut("UpdateHoaDon")]
        public bool UpDateHoaDon(HoaDonThanhToanRequest hoaDon)
        {
            return _iHoaDonRepository.UpdateHoaDon(hoaDon);
        }
        [HttpPut("HuyHD")]
        public IActionResult HuyHD(Guid idhd, Guid idnv)
        {
            var result = _iHoaDonRepository.HuyHD(idhd,idnv);
            return Ok(result);
        }
        [HttpPut("GiaoThanhCong")]
        public IActionResult GiaoThanhCong(Guid idhd, Guid idnv)
        {
            var result = _iHoaDonRepository.ThanhCong(idhd, idnv);
            return Ok(result);
        }
        [HttpPut("HoanHD")]
        public IActionResult HoanHD(Guid idhd, Guid idnv)
        {
            var result = _iHoaDonRepository.HoanHang(idhd, idnv);
            return Ok(result);
        }
        [HttpPut("HoanTCHD")]
        public IActionResult HoanTCHD(Guid idhd, Guid idnv)
        {
            var result = _iHoaDonRepository.HoanHangThanhCong(idhd, idnv);
            return Ok(result);
        }
        [HttpPut("CopyHD")]
        public IActionResult TraHD(Guid idhd, Guid idnv)
        {
            var result = _iHoaDonRepository.CopyHD(idhd, idnv);
            return Ok(result);
        }

        [HttpPut("UpdateGhichu")]
        public bool UpdateGhiChuHD(Guid idhd, Guid idnv, string ghichu)
        {
            return _iHoaDonRepository.UpdateGhiChuHD(idhd, idnv, ghichu);
        }

        [HttpDelete("deleteHoaDon/{id}")]
        public bool Delete(Guid id)
        {
            return _iHoaDonRepository.DeleteHoaDon(id);
        }
        //[HttpGet("PhuongThucThanhToan")]
        //public List<PhuongThucThanhToan> GetAllPTTT()
        //{
        //    return _iHoaDonService.GetAllPTTT();
        //}
        //[HttpPost("PhuongThucThanhToan")]
        //public bool CreatePTT(PhuongThucThanhToan pttt)
        //{
        //    return _iHoaDonService.CreatePTTT(pttt);
        //}
        //[HttpPut("PhuongThucThanhToan")]
        //public bool UpdatePTT(PhuongThucThanhToan pttt)
        //{
        //    return _iHoaDonService.UpdatePTTT(pttt);
        //}
        //[HttpDelete("PhuongThucThanhToan/{id}")]
        //public bool DeletePTT(Guid id)
        //{
        //    return _iHoaDonService.DeletePTTT(id);
        //}
    }
}
