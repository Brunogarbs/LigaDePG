using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

public class PG
{
    [Key]
    public int ID_PG { get; set; }

    [Required]
    [MaxLength(100)]
    public string? Nome_PG { get; set; }
    public byte[]? Imagem { get; set; }

    public ICollection<Pontuacao>? Pontuacoes { get; set; }
}
