using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LigaDePG.Models
{
    [Table("Pontuacoes")]
    public class Pontuacao
    {
        [Key]
        [Column("ID_Pontuacao")]
        public int IdPontuacao { get; set; }

        [Column("Evento")]
        public string? Evento { get; set; }

        [Column("Pontos")]
        public int Pontos { get; set; }

        [Column("ID_PG")]
        public int IdPG { get; set; }

        [Column("Usuario")]
        [StringLength(25)]
        public string? Usuario { get; set; }

        [ForeignKey(nameof(IdPG))]
        public virtual PG? PG { get; set; }
    }
}