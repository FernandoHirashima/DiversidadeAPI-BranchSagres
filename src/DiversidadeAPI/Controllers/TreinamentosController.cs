using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DiversidadeAPI.Controllers
{
    [Authorize(Policy = "RHColab")]
    [ApiController]
    [Route("api/[controller]")]
    public class TreinamentosController : ControllerBase
    {
        private readonly ITreinamentoService _service;

        public TreinamentosController(ITreinamentoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult> PostTreinamento([FromBody] CreateTreinamentoDTO dto)
        {
            var treinamento = await _service.CriarTreinamentoAsync(dto);
            return CreatedAtAction(nameof(GetTreinamentos), new { id = treinamento.Id }, treinamento);
        }

        [HttpGet]
        public async Task<ActionResult<List<TreinamentoAdesaoDTO>>> GetTreinamentos()
        {
            var treinamentos = await _service.GetTreinamentosAsync();
            return Ok(treinamentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TreinamentoDetalhadoDTO>> GetTreinamentoDetalhado(int id)
        {
            var detalhes = await _service.GetTreinamentoDetalhadoAsync(id);
            if (detalhes == null) return NotFound();
            return Ok(detalhes);
        }

        [HttpPost("atribuir")]
        public async Task<ActionResult> AtribuirTreinamento([FromQuery] int colaboradorId, [FromQuery] int treinamentoId)
        {
            await _service.AtribuirTreinamentoAsync(colaboradorId, treinamentoId);
            return NoContent();
        }
    }
}
