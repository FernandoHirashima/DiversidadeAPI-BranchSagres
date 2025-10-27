using DiversidadeAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;



namespace DiversidadeAPI.Controllers
{
    [Authorize(Policy = "RHAdmin")]
    [ApiController]
    [Route("api/[controller]")]
    public class IndicadoresController : ControllerBase
    {
        private readonly IIndicadorService _service;

        public IndicadoresController(IIndicadorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var indicadores = await _service.ObterIndicadoresAsync();
            return Ok(indicadores);
        }
    }
}
