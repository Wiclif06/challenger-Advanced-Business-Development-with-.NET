using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlwaysPet.Api.Models;

[Table("T_AP_CLINICA")]
public class Clinica
{
    [Key]
    [Column("ID_CLINICA")]
    public int Id { get; set; }

    [Required, MaxLength(120)]
    [Column("NM_CLINICA")]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    [Column("DS_CIDADE")]
    public string Cidade { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    [Column("DS_ESPECIALIDADE")]
    public string Especialidade { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [Column("NR_TELEFONE")]
    public string Telefone { get; set; } = string.Empty;

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
