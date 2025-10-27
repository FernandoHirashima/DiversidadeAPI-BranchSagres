using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiversidadeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatosController : ControllerBase
    {
        private readonly ICandidatoService _service;

        public CandidatosController(ICandidatoService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<Candidato>> PostCandidato([FromBody] CreateCandidatoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var novo = await _service.CriarCandidatoAsync(dto);
                return CreatedAtAction(nameof(GetCandidatos), new { id = novo.Id }, novo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Policy = "RHColab")]
        [HttpGet]
        public async Task<ActionResult<List<CandidatoDTO>>> GetCandidatos()
        {
            return Ok(await _service.GetCandidatosAsync());
        }

        [Authorize(Policy = "RHColab")]
        [HttpGet("match/{vagaId}")]
        public async Task<ActionResult<List<CandidatoMatchDTO>>> GetMatches(int vagaId)
        {
            return Ok(await _service.GetMatchesParaVagaAsync(vagaId));
        }
    }
}
