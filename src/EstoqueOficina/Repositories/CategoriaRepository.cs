using EstoqueOficina.Data;
using EstoqueOficina.Models;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Repositories;

public class CategoriaRepository(AppDbContext dbContext) : ICategoriaRepository
{
    public void Salvar(Categoria categoria)
    {
        if (dbContext.Entry(categoria).State == EntityState.Detached)
        {
            if (categoria.Id == 0)
            {
                dbContext.Categorias.Add(categoria);
            }
            else
            {
                dbContext.Categorias.Update(categoria);
            }
        }

        dbContext.SaveChanges();
    }

    public Categoria? BuscarPorId(int id) =>
        dbContext.Categorias.Find(id);

    public List<Categoria> BuscarTodas() =>
        dbContext.Categorias
            .AsNoTracking()
            .OrderBy(categoria => categoria.Nome)
            .ToList();
}
