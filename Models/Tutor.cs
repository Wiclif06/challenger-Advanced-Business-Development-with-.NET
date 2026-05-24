using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlwaysPet.Api.Models;

[Table("T_AP_TUTOR")]
public class Tutor
{
    [Key]
    [Column("ID_TUTOR")]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    [Column("NM_TUTOR")]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(120)]
    [Column("DS_EMAIL")]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [Column("NR_TELEFONE")]
    public string Telefone { get; set; } = string.Empty;

    [Column("DT_CADASTRO")]
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
