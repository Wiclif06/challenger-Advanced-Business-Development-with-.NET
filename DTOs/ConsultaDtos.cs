using System.ComponentModel.DataAnnotations;

namespace AlwaysPet.Api.DTOs;

public record ConsultaResponse(
    int Id,
    int PetId,
    string NomePet,
    int ClinicaId,
    string NomeClinica,
    DateTime DataConsulta,
    string Tipo,
    decimal Valor,
    string? Observacao
);

public record CriarConsultaRequest(
    [Required] int PetId,
    [Required] int ClinicaId,
    [Required] DateTime DataConsulta,
    [Required, MaxLength(40)] string Tipo,
    [Range(0, 999999)] decimal Valor,
    [MaxLength(255)] string? Observacao
);

public record AtualizarConsultaRequest(
    [Required] int PetId,
    [Required] int ClinicaId,
    [Required] DateTime DataConsulta,
    [Required, MaxLength(40)] string Tipo,
    [Range(0, 999999)] decimal Valor,
    [MaxLength(255)] string? Observacao
);
