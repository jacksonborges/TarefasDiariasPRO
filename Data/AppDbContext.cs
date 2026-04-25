
using Microsoft.EntityFrameworkCore;
using TarefasDiariasPRO.Models;

namespace TarefasDiariasPRO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario → Filhos
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Filhos)
                .WithOne(f => f.Usuario)
                .HasForeignKey(f => f.UsuarioId);

            // Filho → Tarefas
            modelBuilder.Entity<Filho>()
                .HasMany(f => f.Tarefas)
                .WithOne(t => t.Filho)
                .HasForeignKey(t => t.FilhoId);
        }

        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Filho> Filhos { get; set; }
        public DbSet<HistoricoRanking> HistoricoRankings { get; set; }
    }
}
