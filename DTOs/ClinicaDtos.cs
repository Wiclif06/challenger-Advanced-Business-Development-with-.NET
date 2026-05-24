using System.ComponentModel.DataAnnotations;

namespace AlwaysPet.Api.DTOs;

public record ClinicaResponse(
    int Id,
    string Nome,
    string Cidade,
    string Especialidade,
    string Telefone
);

public record CriarClinicaRequest(
    [Required, MaxLength(120)] string Nome,
    [Required, MaxLength(80)] string Cidade,
    [Required, MaxLength(80)] string Especialidade,
    [Required, MaxLength(20)] string Telefone
);

public record AtualizarClinicaRequest(
    [Required, MaxLength(120)] string Nome,
    [Required, MaxLength(80)] string Cidade,
    [Required, MaxLength(80)] string Especialidade,
    [Required, MaxLength(20)] string Telefone
);
