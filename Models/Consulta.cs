using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlwaysPet.Api.Models;

[Table("T_AP_CONSULTA")]
public class Consulta
{
    [Key]
    [Column("ID_CONSULTA")]
    public int Id { get; set; }

    [Required]
    [Column("ID_PET")]
    public int PetId { get; set; }

    [Required]
    [Column("ID_CLINICA")]
    public int ClinicaId { get; set; }

    [Column("DT_CONSULTA")]
    public DateTime DataConsulta { get; set; }

    [Required, MaxLength(40)]
    [Column("DS_TIPO")]
    public string Tipo { get; set; } = string.Empty;

    [Range(0, 999999)]
    [Column("VL_CONSULTA")]
    public decimal Valor { get; set; }

    [MaxLength(255)]
    [Column("DS_OBSERVACAO")]
    public string? Observacao { get; set; }

    public Pet? Pet { get; set; }
    public Clinica? Clinica { get; set; }
}
