using EstoqueOficina.Data;

namespace EstoqueOficina.Repositories;

public class TransacaoRepository(AppDbContext dbContext) : ITransacaoRepository
{
    public T Executar<T>(Func<T> operacao)
    {
        using var transacao = dbContext.Database.BeginTransaction();
        var resultado = operacao();
        transacao.Commit();
        return resultado;
    }
}
