using EstoqueOficina.Models;
using EstoqueOficina.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueOficina.Controllers;

public class PecaController(PecaService pecaService) : Controller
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
}
