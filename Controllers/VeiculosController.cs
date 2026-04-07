using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DriveNow.API.Data;
using DriveNow.API.Models;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VeiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> Get()
        {
            return await _context.Veiculos.Include(v => v.Agencia).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult> Post(Veiculo veiculo)
        {
            var agencia = await _context.Agencias.FindAsync(veiculo.AgenciaId);

            if (agencia == null)
                return BadRequest("Agência não existe");

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return Ok(veiculo);
        }
    }
}