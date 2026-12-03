using EstoqueOficina.Models;
using EstoqueOficina.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueOficina.Controllers;

public class PecaController(PecaService pecaService, CategoriaService categoriaService) : Controller
{
    [Authorize(Policy = "QualquerPerfil")]
    [HttpGet]
    public IActionResult Consultar(string? busca)
    {
        var termo = busca ?? string.Empty;
        var modelo = new ConsultaPecasViewModel
        {
            Busca = termo,
            Pecas = pecaService.BuscarPorNome(termo)
        };

        return View(modelo);
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpGet]
    public IActionResult Index() => View(pecaService.ListarTodas());

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpGet]
    public IActionResult Cadastrar()
    {
        PrepararCategorias();
        return View("Formulario", new PecaDTO());
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(PecaDTO dados)
    {
        ValidarCategoria(dados.CategoriaId);
        if (!ModelState.IsValid)
        {
            PrepararCategorias(dados.CategoriaId);
            return View("Formulario", dados);
        }

        try
        {
            pecaService.Cadastrar(dados);
            TempData["Mensagem"] = "Peça cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException excecao)
        {
            ModelState.AddModelError(nameof(dados.Codigo), excecao.Message);
            PrepararCategorias(dados.CategoriaId);
            return View("Formulario", dados);
        }
        catch (ArgumentOutOfRangeException excecao)
        {
            ModelState.AddModelError(nameof(dados.PrecoUnitario), excecao.Message);
            PrepararCategorias(dados.CategoriaId);
            return View("Formulario", dados);
        }
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var peca = pecaService.BuscarPorId(id);
        if (peca is null)
        {
            return NotFound();
        }

        var dados = new PecaDTO
        {
            Codigo = peca.Codigo,
            Nome = peca.Nome,
            UnidadeMedida = peca.UnidadeMedida,
            EstoqueMinimo = peca.EstoqueMinimo,
            PrecoUnitario = peca.PrecoUnitario,
            CategoriaId = peca.CategoriaId
        };
        PrepararCategorias(dados.CategoriaId);
        ViewData["ModoEdicao"] = true;
        return View("Formulario", dados);
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Atualizar(int id, PecaDTO dados)
    {
        ValidarCategoria(dados.CategoriaId);
        if (!ModelState.IsValid)
        {
            PrepararCategorias(dados.CategoriaId);
            ViewData["ModoEdicao"] = true;
            return View("Formulario", dados);
        }

        try
        {
            pecaService.Atualizar(id, dados);
            TempData["Mensagem"] = "Peça atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentOutOfRangeException excecao)
        {
            ModelState.AddModelError(nameof(dados.PrecoUnitario), excecao.Message);
            PrepararCategorias(dados.CategoriaId);
            ViewData["ModoEdicao"] = true;
            return View("Formulario", dados);
        }
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Desativar(int id)
    {
        try
        {
            pecaService.Desativar(id);
            TempData["Mensagem"] = "Peça desativada com sucesso.";
        }
        catch (InvalidOperationException excecao)
        {
            TempData["Erro"] = excecao.Message;
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "SomenteResponsavel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reativar(int id)
    {
        try
        {
            pecaService.Reativar(id);
            TempData["Mensagem"] = "Peça reativada com sucesso.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    private void PrepararCategorias(int categoriaId = 0)
    {
        ViewBag.Categorias = new SelectList(
            categoriaService.BuscarTodas(),
            nameof(Categoria.Id),
            nameof(Categoria.Nome),
            categoriaId);
    }

    private void ValidarCategoria(int categoriaId)
    {
        if (categoriaId > 0 && categoriaService.BuscarPorId(categoriaId) is null)
        {
            ModelState.AddModelError(nameof(PecaDTO.CategoriaId), "Selecione uma categoria válida.");
        }
    }
}
