using Microsoft.AspNetCore.Mvc;
using Project.Service.Interfaces;

namespace Project.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CepController : ControllerBase
    {
        private readonly ICepService _cepService;

        public CepController(ICepService cepService)
        {
            _cepService = cepService;
        }

        [HttpGet("{cep}")]
        public async Task<IActionResult> Get(string cep)
        {
            var result = await _cepService.BuscarCepAsync(cep);

            if (result == null)
                return NotFound(new { message = "CEP não encontrado." });

            return Ok(result);
        }
    }
}
