using System.Globalization;
using System.Text;
using EstoqueOficina.Data;
using EstoqueOficina.Models;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Repositories;

public class PecaRepository(AppDbContext dbContext) : IPecaRepository
{
    public void Salvar(Peca peca)
    {
        if (dbContext.Entry(peca).State == EntityState.Detached)
        {
            if (peca.Id == 0)
            {
                dbContext.Pecas.Add(peca);
            }
            else
            {
                dbContext.Pecas.Update(peca);
            }
        }

        dbContext.SaveChanges();
    }

    public Peca? BuscarPorId(int id) =>
        dbContext.Pecas
            .Include(peca => peca.Categoria)
            .SingleOrDefault(peca => peca.Id == id);

    public List<Peca> ListarTodas() =>
        dbContext.Pecas
            .AsNoTracking()
            .Include(peca => peca.Categoria)
            .ToList()
            .OrderBy(peca => peca.Nome, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    public bool CodigoExiste(string codigo) =>
        dbContext.Pecas.Any(peca => peca.Codigo == codigo);

    public List<Peca> BuscarPorNome(string nome)
    {
        var termo = Normalizar(nome.Trim());
        return dbContext.Pecas
            .AsNoTracking()
            .Include(peca => peca.Categoria)
            .Where(peca => peca.Status != StatusPeca.INATIVA)
            .ToList()
            .Where(peca => termo.Length == 0
                || Normalizar(peca.Nome).Contains(termo)
                || Normalizar(peca.Codigo).Contains(termo))
            .OrderBy(peca => peca.Nome, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private static string Normalizar(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var semAcentos = decomposto
            .Where(caractere => CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            .ToArray();

        return new string(semAcentos).Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }
}
