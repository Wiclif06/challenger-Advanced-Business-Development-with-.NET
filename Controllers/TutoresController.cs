using AlwaysPet.Api.Data;
using AlwaysPet.Api.DTOs;
using AlwaysPet.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlwaysPet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TutoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public TutoresController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todos os tutores cadastrados.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TutorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TutorResponse>>> Listar()
    {
        var tutores = await _context.Tutores
            .OrderBy(t => t.Nome)
            .Select(t => new TutorResponse(t.Id, t.Nome, t.Email, t.Telefone, t.DataCadastro))
            .ToListAsync();

        return Ok(tutores);
    }

    /// <summary>Busca um tutor pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TutorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TutorResponse>> BuscarPorId(int id)
    {
        var tutor = await _context.Tutores.FindAsync(id);

        if (tutor is null)
            return NotFound(new { mensagem = "Tutor não encontrado." });

        return Ok(new TutorResponse(tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, tutor.DataCadastro));
    }

    /// <summary>Busca tutor por e-mail.</summary>
    [HttpGet("email/{email}")]
    [ProducesResponseType(typeof(TutorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TutorResponse>> BuscarPorEmail(string email)
    {
        var tutor = await _context.Tutores
            .FirstOrDefaultAsync(t => t.Email.ToLower() == email.ToLower());

        if (tutor is null)
            return NotFound(new { mensagem = "Tutor não encontrado." });

        return Ok(new TutorResponse(tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, tutor.DataCadastro));
    }

    /// <summary>Busca tutores por nome.</summary>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IEnumerable<TutorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TutorResponse>>> BuscarPorNome([FromQuery] string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return BadRequest(new { mensagem = "Informe um nome para busca." });

        var termo = nome.ToLower();

        var tutores = await _context.Tutores
            .Where(t => t.Nome.ToLower().Contains(termo))
            .OrderBy(t => t.Nome)
            .Select(t => new TutorResponse(t.Id, t.Nome, t.Email, t.Telefone, t.DataCadastro))
            .ToListAsync();

        return Ok(tutores);
    }

    /// <summary>Cadastra um novo tutor.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TutorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TutorResponse>> Cadastrar([FromBody] CriarTutorRequest request)
    {
        var emailJaExiste = await _context.Tutores.AnyAsync(t => t.Email.ToLower() == request.Email.ToLower());

        if (emailJaExiste)
            return BadRequest(new { mensagem = "Já existe tutor cadastrado com este e-mail." });

        var tutor = new Tutor
        {
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim().ToLower(),
            Telefone = request.Telefone.Trim(),
            DataCadastro = DateTime.UtcNow
        };

        _context.Tutores.Add(tutor);
        await _context.SaveChangesAsync();

        var response = new TutorResponse(tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, tutor.DataCadastro);

        return CreatedAtAction(nameof(BuscarPorId), new { id = tutor.Id }, response);
    }

    /// <summary>Atualiza um tutor existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TutorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TutorResponse>> Atualizar(int id, [FromBody] AtualizarTutorRequest request)
    {
        var tutor = await _context.Tutores.FindAsync(id);

        if (tutor is null)
            return NotFound(new { mensagem = "Tutor não encontrado." });

        var emailJaExiste = await _context.Tutores
            .AnyAsync(t => t.Id != id && t.Email.ToLower() == request.Email.ToLower());

        if (emailJaExiste)
            return BadRequest(new { mensagem = "Já existe outro tutor com este e-mail." });

        tutor.Nome = request.Nome.Trim();
        tutor.Email = request.Email.Trim().ToLower();
        tutor.Telefone = request.Telefone.Trim();

        await _context.SaveChangesAsync();

        return Ok(new TutorResponse(tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, tutor.DataCadastro));
    }

    /// <summary>Remove um tutor pelo identificador.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var tutor = await _context.Tutores.FindAsync(id);

        if (tutor is null)
            return NotFound(new { mensagem = "Tutor não encontrado." });

        _context.Tutores.Remove(tutor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
