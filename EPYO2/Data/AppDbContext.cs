using EPYO2.Models;
using Microsoft.EntityFrameworkCore;

namespace EPYO2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
    }
}
