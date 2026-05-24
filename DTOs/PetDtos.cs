using System.ComponentModel.DataAnnotations;

namespace AlwaysPet.Api.DTOs;

public record PetResponse(
    int Id,
    string Nome,
    string Especie,
    string? Raca,
    int Idade,
    string Status,
    int TutorId
);

public record CriarPetRequest(
    [Required] int TutorId,
    [Required, MaxLength(80)] string Nome,
    [Required, MaxLength(40)] string Especie,
    [MaxLength(80)] string? Raca,
    [Range(0, 40)] int Idade,
    [Required, MaxLength(20)] string Status
);

public record AtualizarPetRequest(
    [Required] int TutorId,
    [Required, MaxLength(80)] string Nome,
    [Required, MaxLength(40)] string Especie,
    [MaxLength(80)] string? Raca,
    [Range(0, 40)] int Idade,
    [Required, MaxLength(20)] string Status
);
