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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura relacionamentos com DeleteBehavior.SetNull para evitar perda em cascata no MySQL
            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Responsavel)
                .WithMany()
                .HasForeignKey(t => t.ResponsavelId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Grupo)
                .WithMany(g => g.Tarefas)
                .HasForeignKey(t => t.GrupoId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Etiqueta)
                .WithMany(e => e.Tarefas)
                .HasForeignKey(t => t.EtiquetaId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Grupo>()
                .HasOne(g => g.Criador)
                .WithMany()
                .HasForeignKey(g => g.CriadorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Chat>()
                .HasOne(c => c.Remetente)
                .WithMany()
                .HasForeignKey(c => c.RemetenteId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Chat>()
                .HasOne(c => c.Grupo)
                .WithMany(g => g.Mensagens)
                .HasForeignKey(c => c.GrupoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}



