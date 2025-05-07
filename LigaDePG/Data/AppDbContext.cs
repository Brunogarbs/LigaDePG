using Microsoft.EntityFrameworkCore;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PG> PGs { get; set; }
    public DbSet<Pontuacao> Pontuacoes { get; set; }
    public DbSet<Usuarios> Usuarios { get; set; }

}
