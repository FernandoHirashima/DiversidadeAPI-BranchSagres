using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Models;
using DiversidadeAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiversidadeAPI.Controllers
{
    [Authorize(Policy = "RHColab")]
    [ApiController]
    [Route("api/[controller]")]
    public class VagasController : ControllerBase
    {
        private readonly IVagaService _service;

        public VagasController(IVagaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<Vaga>> PostVaga(CreateVagaDTO dto)
        {
            var vaga = await _service.CriarVagaAsync(dto);
            return CreatedAtAction(nameof(GetVagas), new { id = vaga.Id }, vaga);
        }

        [HttpGet]
        public async Task<ActionResult<List<VagaDTO>>> GetVagas()
        {
            var vagas = await _service.GetVagasAsync();
            return Ok(vagas);
        }
    }
}
