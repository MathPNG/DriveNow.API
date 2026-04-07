using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DriveNow.API.Data;
using DriveNow.API.Models;
using DriveNow.API.Services;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgenciaController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ViaCepService _viaCepService;

        public AgenciaController(AppDbContext context, ViaCepService viaCepService)
        {
            _context = context;
            _viaCepService = viaCepService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> Get()
        {
            return await _context.Agencias.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult> Post(Agencia agencia)
        {
            var viaCep = await _viaCepService.BuscarCep(agencia.Cep);

            if (viaCep == null || viaCep.Cep == null)
                return BadRequest("CEP inválido");

            agencia.Logradouro = viaCep.Logradouro ?? "";
            agencia.Bairro = viaCep.Bairro ?? "";
            agencia.Localidade = viaCep.Localidade ?? "";
            agencia.Uf = viaCep.Uf ?? "";

            _context.Agencias.Add(agencia);
            await _context.SaveChangesAsync();

            return Ok(agencia);
        }
    }
}