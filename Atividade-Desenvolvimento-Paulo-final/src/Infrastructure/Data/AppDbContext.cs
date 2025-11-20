using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(b =>
            {
                b.ToTable("Categorias");
                b.HasKey(c => c.Id);
                b.Property(c => c.Nome).IsRequired().HasMaxLength(100);
                b.Property(c => c.Descricao).HasMaxLength(500);
                b.HasMany(c => c.Produtos)
                 .WithOne(p => p.Categoria)
                 .HasForeignKey(p => p.CategoriaId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Produto>(b =>
            {
                b.ToTable("Produtos");
                b.HasKey(p => p.Id);
                b.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                b.Property(p => p.Preco).HasColumnType("decimal(18,2)");
                b.Property(p => p.CategoriaId).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
