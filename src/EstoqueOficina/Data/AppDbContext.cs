using Microsoft.EntityFrameworkCore;
using EstoqueOficina.Models;

namespace EstoqueOficina.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Peca> Pecas => Set<Peca>();
    public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>()
            .HasIndex(categoria => categoria.Nome)
            .IsUnique();

        modelBuilder.Entity<Peca>(entity =>
        {
            entity.HasIndex(peca => peca.Codigo).IsUnique();
            entity.Property(peca => peca.QuantidadeAtual).HasPrecision(18, 3);
            entity.Property(peca => peca.EstoqueMinimo).HasPrecision(18, 3);
            entity.Property(peca => peca.PrecoUnitario).HasPrecision(18, 2);
            entity.HasOne(peca => peca.Categoria)
                .WithMany(categoria => categoria.Pecas)
                .HasForeignKey(peca => peca.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.Property(movimentacao => movimentacao.Quantidade).HasPrecision(18, 3);
            entity.Property(movimentacao => movimentacao.PrecoUnitario).HasPrecision(18, 2);
            entity.Property(movimentacao => movimentacao.SaldoApos).HasPrecision(18, 3);
            entity.HasOne(movimentacao => movimentacao.Peca)
                .WithMany(peca => peca.Movimentacoes)
                .HasForeignKey(movimentacao => movimentacao.PecaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(movimentacao => movimentacao.Usuario)
                .WithMany(usuario => usuario.Movimentacoes)
                .HasForeignKey(movimentacao => movimentacao.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
