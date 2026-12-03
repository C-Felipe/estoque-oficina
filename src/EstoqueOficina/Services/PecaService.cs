using EstoqueOficina.Models;
using EstoqueOficina.Repositories;

namespace EstoqueOficina.Services;

public class PecaService(IPecaRepository pecaRepository)
{
    public Peca Cadastrar(PecaDTO dados)
    {
        var codigo = dados.Codigo.Trim();
        // RN06
        if (pecaRepository.CodigoExiste(codigo))
        {
            throw new InvalidOperationException("Já existe uma peça com este código");
        }

        // RN09
        var peca = new Peca(
            codigo,
            dados.Nome.Trim(),
            dados.UnidadeMedida.Trim(),
            ObterEstoqueMinimo(dados),
            dados.CategoriaId,
            ObterPrecoUnitario(dados));
        pecaRepository.Salvar(peca);
        return peca;
    }

    public Peca Atualizar(int id, PecaDTO dados)
    {
        var peca = pecaRepository.BuscarPorId(id)
            ?? throw new KeyNotFoundException("Peça não encontrada.");

        peca.Nome = dados.Nome.Trim();
        peca.UnidadeMedida = dados.UnidadeMedida.Trim();
        peca.EstoqueMinimo = ObterEstoqueMinimo(dados);
        peca.AtualizarPrecoUnitario(ObterPrecoUnitario(dados));
        peca.CategoriaId = dados.CategoriaId;
        // RN10
        peca.AtualizarStatus();

        pecaRepository.Salvar(peca);
        return peca;
    }

    public List<Peca> BuscarPorNome(string nome) =>
        pecaRepository.BuscarPorNome(nome);

    public List<Peca> ListarTodas() =>
        pecaRepository.ListarTodas();

    public Peca? BuscarPorId(int id) =>
        pecaRepository.BuscarPorId(id);

    public void Desativar(int id)
    {
        var peca = pecaRepository.BuscarPorId(id)
            ?? throw new KeyNotFoundException("Peça não encontrada.");

        // RN08
        peca.Desativar();
        pecaRepository.Salvar(peca);
    }

    public void Reativar(int id)
    {
        var peca = pecaRepository.BuscarPorId(id)
            ?? throw new KeyNotFoundException("Peça não encontrada.");

        peca.Reativar();
        pecaRepository.Salvar(peca);
    }

    private static decimal ObterEstoqueMinimo(PecaDTO dados) =>
        dados.EstoqueMinimo
        ?? throw new ArgumentException("Informe o estoque mínimo.", nameof(dados));

    private static decimal ObterPrecoUnitario(PecaDTO dados) =>
        dados.PrecoUnitario
        ?? throw new ArgumentException("Informe o preço unitário.", nameof(dados));
}
