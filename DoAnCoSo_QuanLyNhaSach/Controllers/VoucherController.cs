
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private  readonly IVoucherRepository _voucherRepository;
        public VoucherController(IVoucherRepository voucherRepository)
        {
            _voucherRepository = voucherRepository;
        }

        // GET: api/<VoucherController>
        [HttpGet]
        public List<Voucher> Get()
        {
            return _voucherRepository.GetAll();
        }

        // GET api/<VoucherController>/5
        [HttpGet("{id}")]
        public Voucher Get(Guid id)
        {
            return _voucherRepository.GetById(id);
        }

        // POST api/<VoucherController>
        [HttpPost]
        public bool Post(VoucherView voucher)
        {
            return _voucherRepository.Add(voucher);
        }

        // PUT api/<VoucherController>/5
        [HttpPut("{id}")]
        public bool Put(Guid id, VoucherView voucherview)
        {
            var voucher= _voucherRepository.GetById(id);
            if(voucher != null)
            {
                return _voucherRepository.Update(voucher.ID,voucherview);
            }
            else
            {
                return false;   
            }
        }

        // DELETE api/<VoucherController>/5
        [HttpDelete("{id}")]
        public bool Delete(Guid id)
        {
            var voucher = _voucherRepository.GetById(id);
            if (voucher != null)
            {
                return _voucherRepository.Delete(voucher.ID);
            }
            else
            {
                return false;
            }
        }
        [HttpGet("GetVoucherByMa")]
        public Voucher? GetVoucherByMa(string ma)
        {
            return _voucherRepository.GetVoucherByMa(ma);
        }
        [HttpGet("GetAllVoucherByTien")]
        public List<Voucher> GetAllVoucherByTien(int tongTien)
        {
            return _voucherRepository.GetAllVoucherByTien(tongTien);
        }
    }
}
