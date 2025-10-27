using Microsoft.EntityFrameworkCore;
using DiversidadeAPI.Models;

namespace DiversidadeAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Colaborador> Colaboradores { get; set; }
        public DbSet<Treinamento> Treinamentos { get; set; }
        public DbSet<ColaboradorTreinamento> ColaboradorTreinamentos { get; set; }
        public DbSet<Vaga> Vagas { get; set; }
        public DbSet<Candidato> Candidatos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColaboradorTreinamento>()
                .HasKey(ct => new { ct.ColaboradorId, ct.TreinamentoId });

            modelBuilder.Entity<ColaboradorTreinamento>()
                .HasOne(ct => ct.Colaborador)
                .WithMany(c => c.Treinamentos)
                .HasForeignKey(ct => ct.ColaboradorId);

            modelBuilder.Entity<ColaboradorTreinamento>()
                .HasOne(ct => ct.Treinamento)
                .WithMany(t => t.Colaboradores)
                .HasForeignKey(ct => ct.TreinamentoId);
        }
    }
}
