using System.ComponentModel.DataAnnotations;

namespace AlwaysPet.Api.DTOs;

public record TutorResponse(
    int Id,
    string Nome,
    string Email,
    string Telefone,
    DateTime DataCadastro
);

public record CriarTutorRequest(
    [Required, MaxLength(100)] string Nome,
    [Required, EmailAddress, MaxLength(120)] string Email,
    [Required, MaxLength(20)] string Telefone
);

public record AtualizarTutorRequest(
    [Required, MaxLength(100)] string Nome,
    [Required, EmailAddress, MaxLength(120)] string Email,
    [Required, MaxLength(20)] string Telefone
);
