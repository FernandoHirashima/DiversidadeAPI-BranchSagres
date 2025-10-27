using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[Authorize(Policy = "RHColab")]

[ApiController]
[Route("api/[controller]")]
public class ColaboradoresController : ControllerBase
{
    private readonly IColaboradorService _service;

    public ColaboradoresController(IColaboradorService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<Colaborador>> PostColaborador([FromBody] CreateColaboradorDTO dto)
    {
        var novo = await _service.CriarColaborador(dto);
        return CreatedAtAction(nameof(GetColaboradores), new { id = novo.Id }, novo);
    }

    [HttpGet]
    public async Task<ActionResult<List<ColaboradorDTO>>> GetColaboradores([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var colaboradores = await _service.GetColaboradoresAsync(page, pageSize);
        return Ok(colaboradores);
    }
}
