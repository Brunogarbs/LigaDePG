using LigaDePG.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaDePG.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PG> PGs { get; set; }
        public DbSet<Pontuacao> Pontuacoes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NomeUsuario)
                .IsUnique();

            modelBuilder.Entity<Pontuacao>()
                .HasOne(p => p.PG)
                .WithMany(pg => pg.Pontuacoes)
                .HasForeignKey(p => p.IdPG)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}