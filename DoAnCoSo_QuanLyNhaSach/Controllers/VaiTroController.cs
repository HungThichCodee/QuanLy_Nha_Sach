
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DoAnCoSo_QuanLyNhaSach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VaiTroController : ControllerBase
    {
        private readonly IVaiTroRepository _vaiTroRepository;

        public VaiTroController(IVaiTroRepository vaiTroRepository)
        {
            _vaiTroRepository = vaiTroRepository;
        }

        // GET: api/<VaiTroController>
        [HttpGet]
        public async  Task<IActionResult> GetAllVaiTros()
        {
            var vaitro = _vaiTroRepository.GetAllVaiTro();
            return Ok(vaitro);
        }

        // GET api/<VaiTroController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var vaitro = _vaiTroRepository.GetVaiTroById(id);
            if(vaitro == null)
            {
                return NotFound();
            }
            return Ok(vaitro);
        }

        // POST api/<VaiTroController>
        [HttpPost]
        public bool AddVaiTro(string ten, int trangthai)
        {
           return _vaiTroRepository.CreateVaiTro(ten, trangthai);
        }


        // PUT api/<VaiTroController>/5
        [HttpPut("{id}")]
        public  IActionResult UpdateVaiTro(Guid id, string ten, int trnagthai)
        {
            var vt = _vaiTroRepository.GetVaiTroById(id);
           if(vt!= null)
            {
                _vaiTroRepository.UpdateVaiTro(vt.ID, ten,trnagthai);
                return Ok();
            }
           return BadRequest();
            
            
        }

        // DELETE api/<VaiTroController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVaiTro(Guid id)
        {
            var vt = _vaiTroRepository.DeleteVaiTro(id);
            return Ok();
        }
    }
}
