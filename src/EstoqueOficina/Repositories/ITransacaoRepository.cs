namespace EstoqueOficina.Repositories;

public interface ITransacaoRepository
{
    T Executar<T>(Func<T> operacao);
}
