using EstoqueOficina.Models;
using EstoqueOficina.Repositories;

namespace EstoqueOficina.Services;

public class CategoriaService(ICategoriaRepository categoriaRepository)
{
    public List<Categoria> BuscarTodas() =>
        categoriaRepository.BuscarTodas();

    public Categoria? BuscarPorId(int id) =>
        categoriaRepository.BuscarPorId(id);

    public Categoria Cadastrar(string nome)
    {
        var nomeNormalizado = nome?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nomeNormalizado))
        {
            throw new ArgumentException("O nome da categoria é obrigatório.", nameof(nome));
        }

        if (categoriaRepository.BuscarTodas().Any(categoria =>
                string.Equals(categoria.Nome, nomeNormalizado, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Já existe uma categoria com este nome.");
        }

        var categoria = new Categoria(nomeNormalizado);
        categoriaRepository.Salvar(categoria);
        return categoria;
    }
}
