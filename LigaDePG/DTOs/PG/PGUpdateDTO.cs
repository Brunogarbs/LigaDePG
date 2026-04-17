namespace LigaDePG.DTOs.PG
{
    public class PGUpdateDTO
    {
        public int IdPG { get; set; }
        public string? NomePG { get; set; }
        public IFormFile? Imagem { get; set; }
    }
}