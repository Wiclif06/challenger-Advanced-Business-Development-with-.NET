using AlwaysPet.Api.Data;
using AlwaysPet.Api.DTOs;
using AlwaysPet.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlwaysPet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConsultasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ConsultasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as consultas veterinárias.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ConsultaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ConsultaResponse>>> Listar()
    {
        var consultas = await _context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .OrderByDescending(c => c.DataConsulta)
            .Select(c => new ConsultaResponse(
                c.Id,
                c.PetId,
                c.Pet!.Nome,
                c.ClinicaId,
                c.Clinica!.Nome,
                c.DataConsulta,
                c.Tipo,
                c.Valor,
                c.Observacao))
            .ToListAsync();

        return Ok(consultas);
    }

    /// <summary>Busca uma consulta pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ConsultaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConsultaResponse>> BuscarPorId(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consulta is null)
            return NotFound(new { mensagem = "Consulta não encontrada." });

        return Ok(new ConsultaResponse(
            consulta.Id,
            consulta.PetId,
            consulta.Pet!.Nome,
            consulta.ClinicaId,
            consulta.Clinica!.Nome,
            consulta.DataConsulta,
            consulta.Tipo,
            consulta.Valor,
            consulta.Observacao));
    }

    /// <summary>Busca consultas de um pet.</summary>
    [HttpGet("pet/{petId:int}")]
    [ProducesResponseType(typeof(IEnumerable<ConsultaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ConsultaResponse>>> BuscarPorPet(int petId)
    {
        var consultas = await _context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .Where(c => c.PetId == petId)
            .OrderByDescending(c => c.DataConsulta)
            .Select(c => new ConsultaResponse(c.Id, c.PetId, c.Pet!.Nome, c.ClinicaId, c.Clinica!.Nome, c.DataConsulta, c.Tipo, c.Valor, c.Observacao))
            .ToListAsync();

        return Ok(consultas);
    }

    /// <summary>Busca consultas por tipo de atendimento.</summary>
    [HttpGet("tipo/{tipo}")]
    [ProducesResponseType(typeof(IEnumerable<ConsultaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ConsultaResponse>>> BuscarPorTipo(string tipo)
    {
        var consultas = await _context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .Where(c => c.Tipo.ToLower() == tipo.ToLower())
            .OrderByDescending(c => c.DataConsulta)
            .Select(c => new ConsultaResponse(c.Id, c.PetId, c.Pet!.Nome, c.ClinicaId, c.Clinica!.Nome, c.DataConsulta, c.Tipo, c.Valor, c.Observacao))
            .ToListAsync();

        return Ok(consultas);
    }

    /// <summary>Cadastra uma nova consulta veterinária.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ConsultaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultaResponse>> Cadastrar([FromBody] CriarConsultaRequest request)
    {
        var pet = await _context.Pets.FindAsync(request.PetId);
        if (pet is null)
            return BadRequest(new { mensagem = "Pet informado não existe." });

        var clinica = await _context.Clinicas.FindAsync(request.ClinicaId);
        if (clinica is null)
            return BadRequest(new { mensagem = "Clínica informada não existe." });

        var consulta = new Consulta
        {
            PetId = request.PetId,
            ClinicaId = request.ClinicaId,
            DataConsulta = request.DataConsulta,
            Tipo = request.Tipo.Trim().ToUpper(),
            Valor = request.Valor,
            Observacao = request.Observacao?.Trim()
        };

        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync();

        var response = new ConsultaResponse(consulta.Id, pet.Id, pet.Nome, clinica.Id, clinica.Nome, consulta.DataConsulta, consulta.Tipo, consulta.Valor, consulta.Observacao);

        return CreatedAtAction(nameof(BuscarPorId), new { id = consulta.Id }, response);
    }

    /// <summary>Atualiza uma consulta existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ConsultaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultaResponse>> Atualizar(int id, [FromBody] AtualizarConsultaRequest request)
    {
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is null)
            return NotFound(new { mensagem = "Consulta não encontrada." });

        var pet = await _context.Pets.FindAsync(request.PetId);
        if (pet is null)
            return BadRequest(new { mensagem = "Pet informado não existe." });

        var clinica = await _context.Clinicas.FindAsync(request.ClinicaId);
        if (clinica is null)
            return BadRequest(new { mensagem = "Clínica informada não existe." });

        consulta.PetId = request.PetId;
        consulta.ClinicaId = request.ClinicaId;
        consulta.DataConsulta = request.DataConsulta;
        consulta.Tipo = request.Tipo.Trim().ToUpper();
        consulta.Valor = request.Valor;
        consulta.Observacao = request.Observacao?.Trim();

        await _context.SaveChangesAsync();

        return Ok(new ConsultaResponse(consulta.Id, pet.Id, pet.Nome, clinica.Id, clinica.Nome, consulta.DataConsulta, consulta.Tipo, consulta.Valor, consulta.Observacao));
    }

    /// <summary>Remove uma consulta pelo identificador.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var consulta = await _context.Consultas.FindAsync(id);

        if (consulta is null)
            return NotFound(new { mensagem = "Consulta não encontrada." });

        _context.Consultas.Remove(consulta);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
