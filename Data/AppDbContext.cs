
using Microsoft.EntityFrameworkCore;
using TarefasDiariasPRO.Models;

namespace TarefasDiariasPRO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Filho> Filhos { get; set; }
    }
}
