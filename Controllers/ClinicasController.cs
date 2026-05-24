using AlwaysPet.Api.Data;
using AlwaysPet.Api.DTOs;
using AlwaysPet.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlwaysPet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClinicasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClinicasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as clínicas cadastradas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClinicaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicaResponse>>> Listar()
    {
        var clinicas = await _context.Clinicas
            .OrderBy(c => c.Nome)
            .Select(c => new ClinicaResponse(c.Id, c.Nome, c.Cidade, c.Especialidade, c.Telefone))
            .ToListAsync();

        return Ok(clinicas);
    }

    /// <summary>Busca uma clínica pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClinicaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicaResponse>> BuscarPorId(int id)
    {
        var clinica = await _context.Clinicas.FindAsync(id);

        if (clinica is null)
            return NotFound(new { mensagem = "Clínica não encontrada." });

        return Ok(new ClinicaResponse(clinica.Id, clinica.Nome, clinica.Cidade, clinica.Especialidade, clinica.Telefone));
    }

    /// <summary>Busca clínicas por cidade.</summary>
    [HttpGet("cidade/{cidade}")]
    [ProducesResponseType(typeof(IEnumerable<ClinicaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicaResponse>>> BuscarPorCidade(string cidade)
    {
        var clinicas = await _context.Clinicas
            .Where(c => c.Cidade.ToLower().Contains(cidade.ToLower()))
            .Select(c => new ClinicaResponse(c.Id, c.Nome, c.Cidade, c.Especialidade, c.Telefone))
            .ToListAsync();

        return Ok(clinicas);
    }

    /// <summary>Busca clínicas por especialidade.</summary>
    [HttpGet("especialidade/{especialidade}")]
    [ProducesResponseType(typeof(IEnumerable<ClinicaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicaResponse>>> BuscarPorEspecialidade(string especialidade)
    {
        var clinicas = await _context.Clinicas
            .Where(c => c.Especialidade.ToLower().Contains(especialidade.ToLower()))
            .Select(c => new ClinicaResponse(c.Id, c.Nome, c.Cidade, c.Especialidade, c.Telefone))
            .ToListAsync();

        return Ok(clinicas);
    }

    /// <summary>Busca clínicas por termo livre.</summary>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IEnumerable<ClinicaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ClinicaResponse>>> BuscarPorTermo([FromQuery] string? termo)
    {
        if (string.IsNullOrWhiteSpace(termo))
            return BadRequest(new { mensagem = "Informe um termo para busca." });

        var consulta = termo.ToLower();

        var clinicas = await _context.Clinicas
            .Where(c =>
                c.Nome.ToLower().Contains(consulta) ||
                c.Cidade.ToLower().Contains(consulta) ||
                c.Especialidade.ToLower().Contains(consulta))
            .Select(c => new ClinicaResponse(c.Id, c.Nome, c.Cidade, c.Especialidade, c.Telefone))
            .ToListAsync();

        return Ok(clinicas);
    }

    /// <summary>Cadastra uma nova clínica.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClinicaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClinicaResponse>> Cadastrar([FromBody] CriarClinicaRequest request)
    {
        var clinica = new Clinica
        {
            Nome = request.Nome.Trim(),
            Cidade = request.Cidade.Trim(),
            Especialidade = request.Especialidade.Trim(),
            Telefone = request.Telefone.Trim()
        };

        _context.Clinicas.Add(clinica);
        await _context.SaveChangesAsync();

        var response = new ClinicaResponse(clinica.Id, clinica.Nome, clinica.Cidade, clinica.Especialidade, clinica.Telefone);

        return CreatedAtAction(nameof(BuscarPorId), new { id = clinica.Id }, response);
    }

    /// <summary>Atualiza uma clínica existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClinicaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicaResponse>> Atualizar(int id, [FromBody] AtualizarClinicaRequest request)
    {
        var clinica = await _context.Clinicas.FindAsync(id);

        if (clinica is null)
            return NotFound(new { mensagem = "Clínica não encontrada." });

        clinica.Nome = request.Nome.Trim();
        clinica.Cidade = request.Cidade.Trim();
        clinica.Especialidade = request.Especialidade.Trim();
        clinica.Telefone = request.Telefone.Trim();

        await _context.SaveChangesAsync();

        return Ok(new ClinicaResponse(clinica.Id, clinica.Nome, clinica.Cidade, clinica.Especialidade, clinica.Telefone));
    }

    /// <summary>Remove uma clínica pelo identificador.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var clinica = await _context.Clinicas.FindAsync(id);

        if (clinica is null)
            return NotFound(new { mensagem = "Clínica não encontrada." });

        _context.Clinicas.Remove(clinica);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
