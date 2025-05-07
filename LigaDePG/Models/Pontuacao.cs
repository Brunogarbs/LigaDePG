using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Pontuacao
{
    [Key]
    public int ID_Pontuacao { get; set; }

    [Required]
    public string? Evento { get; set; }

    [Range(0, 10000)]
    public int Pontos { get; set; }

    [ForeignKey("PG")]
    public int ID_PG { get; set; }

    public PG? PG { get; set; }

    public string? Usuario { get; set; }
}
