using AlwaysPet.Api.Data;
using AlwaysPet.Api.DTOs;
using AlwaysPet.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlwaysPet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PetsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PetResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetResponse>>> Listar()
    {
        var pets = await _context.Pets
            .OrderBy(p => p.Nome)
            .Select(p => new PetResponse(p.Id, p.Nome, p.Especie, p.Raca, p.Idade, p.Status, p.TutorId))
            .ToListAsync();

        return Ok(pets);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetResponse>> BuscarPorId(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet is null)
            return NotFound(new { mensagem = "Pet não encontrado." });

        return Ok(new PetResponse(pet.Id, pet.Nome, pet.Especie, pet.Raca, pet.Idade, pet.Status, pet.TutorId));
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType(typeof(IEnumerable<PetResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PetResponse>>> BuscarPorStatus(string status)
    {
        var pets = await _context.Pets
            .Where(p => p.Status.ToLower() == status.ToLower())
            .Select(p => new PetResponse(p.Id, p.Nome, p.Especie, p.Raca, p.Idade, p.Status, p.TutorId))
            .ToListAsync();

        return Ok(pets);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PetResponse>> Cadastrar([FromBody] CriarPetRequest request)
    {
        var tutorExiste = await _context.Tutores.AnyAsync(t => t.Id == request.TutorId);

        if (!tutorExiste)
            return BadRequest(new { mensagem = "Tutor informado não existe." });

        var pet = new Pet
        {
            TutorId = request.TutorId,
            Nome = request.Nome.Trim(),
            Especie = request.Especie.Trim(),
            Raca = request.Raca?.Trim(),
            Idade = request.Idade,
            Status = request.Status.Trim().ToUpper()
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        var response = new PetResponse(pet.Id, pet.Nome, pet.Especie, pet.Raca, pet.Idade, pet.Status, pet.TutorId);

        return CreatedAtAction(nameof(BuscarPorId), new { id = pet.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetResponse>> Atualizar(int id, [FromBody] AtualizarPetRequest request)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet is null)
            return NotFound(new { mensagem = "Pet não encontrado." });

        pet.TutorId = request.TutorId;
        pet.Nome = request.Nome.Trim();
        pet.Especie = request.Especie.Trim();
        pet.Raca = request.Raca?.Trim();
        pet.Idade = request.Idade;
        pet.Status = request.Status.Trim().ToUpper();

        await _context.SaveChangesAsync();

        return Ok(new PetResponse(pet.Id, pet.Nome, pet.Especie, pet.Raca, pet.Idade, pet.Status, pet.TutorId));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet is null)
            return NotFound(new { mensagem = "Pet não encontrado." });

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
