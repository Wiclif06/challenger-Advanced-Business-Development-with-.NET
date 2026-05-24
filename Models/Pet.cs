using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlwaysPet.Api.Models;

[Table("T_AP_PET")]
public class Pet
{
    [Key]
    [Column("ID_PET")]
    public int Id { get; set; }

    [Required]
    [Column("ID_TUTOR")]
    public int TutorId { get; set; }

    [Required, MaxLength(80)]
    [Column("NM_PET")]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    [Column("DS_ESPECIE")]
    public string Especie { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("DS_RACA")]
    public string? Raca { get; set; }

    [Range(0, 40)]
    [Column("NR_IDADE")]
    public int Idade { get; set; }

    [Required, MaxLength(20)]
    [Column("DS_STATUS")]
    public string Status { get; set; } = "ATIVO";

    public Tutor? Tutor { get; set; }
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
