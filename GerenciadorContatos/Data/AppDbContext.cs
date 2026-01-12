using Microsoft.EntityFrameworkCore;
using GerenciadorContatos.Models;

namespace GerenciadorContatos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Tabelas do Banco
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Telefone> Telefones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamento: Pessoa tem muitos telefones
            modelBuilder.Entity<Pessoa>()
                .HasMany(p => p.Telefones)
                .WithOne(t => t.Pessoa)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Regra de Integridade: Impede números duplicados para a mesma pessoa
            modelBuilder.Entity<Telefone>()
                .HasIndex(t => new { t.PessoaId, t.Numero })
                .IsUnique();
        }
    }
}