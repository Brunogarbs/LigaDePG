using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LigaDePG.Models
{
    [Table("PGs")]
    public class PG
    {
        [Key]
        [Column("ID_PG")]
        public int IdPG { get; set; }

        [Column("Nome_PG")]
        public string? NomePG { get; set; }

        [Column("Imagem")]
        public byte[]? Imagem { get; set; }

        public virtual ICollection<Pontuacao> Pontuacoes { get; set; } = new List<Pontuacao>();
    }
}