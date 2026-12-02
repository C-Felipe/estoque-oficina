using EstoqueOficina.Data;
using EstoqueOficina.Models;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Repositories;

public class MovimentacaoRepository(AppDbContext dbContext) : IMovimentacaoRepository
{
    public void Salvar(Movimentacao movimentacao)
    {
        dbContext.Movimentacoes.Add(movimentacao);
        dbContext.SaveChanges();
    }

    public List<Movimentacao> ListarPorPeca(int pecaId) =>
        dbContext.Movimentacoes
            .AsNoTracking()
            .Include(movimentacao => movimentacao.Peca)
            .Include(movimentacao => movimentacao.Usuario)
            .Where(movimentacao => movimentacao.PecaId == pecaId)
            .OrderByDescending(movimentacao => movimentacao.DataHora)
            .ToList();

    public List<Movimentacao> ListarTodas() =>
        dbContext.Movimentacoes
            .AsNoTracking()
            .Include(movimentacao => movimentacao.Peca)
            .Include(movimentacao => movimentacao.Usuario)
            .OrderByDescending(movimentacao => movimentacao.DataHora)
            .ToList();
}
