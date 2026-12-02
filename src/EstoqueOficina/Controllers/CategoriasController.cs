using EstoqueOficina.Models;
using EstoqueOficina.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueOficina.Controllers;

[Authorize(Policy = "SomenteResponsavel")]
public class CategoriasController(CategoriaService categoriaService) : Controller
{
    [HttpGet]
    public IActionResult Index() =>
        View(new CategoriaCadastroViewModel
        {
            Categorias = categoriaService.BuscarTodas()
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(CategoriaCadastroViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            try
            {
                categoriaService.Cadastrar(modelo.Nome);
                TempData["Mensagem"] = "Categoria cadastrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException excecao)
            {
                ModelState.AddModelError(nameof(modelo.Nome), excecao.Message);
            }
        }

        modelo.Categorias = categoriaService.BuscarTodas();
        return View("Index", modelo);
    }
}
