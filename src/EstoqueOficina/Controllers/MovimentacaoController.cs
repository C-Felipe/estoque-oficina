using System.Globalization;
using System.Security.Claims;
using EstoqueOficina.Models;
using EstoqueOficina.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueOficina.Controllers;

[Authorize(Policy = "SomenteResponsavel")]
public class MovimentacaoController(
    MovimentacaoService movimentacaoService,
    PecaService pecaService) : Controller
{
    private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

    [HttpGet]
    public IActionResult Historico(int? pecaId) =>
        View(new HistoricoMovimentacoesViewModel
        {
            PecaId = pecaId,
            Pecas = pecaService.ListarTodas(),
            Movimentacoes = movimentacaoService.ConsultarHistorico(pecaId)
        });

    [HttpGet]
    public IActionResult Entrada() => View("Entrada", CriarModelo());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Entrada(MovimentacaoFormularioViewModel modelo) =>
        Registrar(modelo, TipoMovimentacao.ENTRADA);

    [HttpGet]
    public IActionResult Saida() => View("Saida", CriarModelo());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Saida(MovimentacaoFormularioViewModel modelo) =>
        Registrar(modelo, TipoMovimentacao.SAIDA);

    private IActionResult Registrar(MovimentacaoFormularioViewModel modelo, TipoMovimentacao tipo)
    {
        var acao = tipo == TipoMovimentacao.ENTRADA ? nameof(Entrada) : nameof(Saida);
        if (modelo.PecaId <= 0)
        {
            ModelState.AddModelError(nameof(modelo.PecaId), "Selecione uma peça.");
        }

        var culturaQuantidade = modelo.Quantidade?.Contains(',') == true
            ? CulturaPtBr
            : CultureInfo.InvariantCulture;
        if (!decimal.TryParse(
                modelo.Quantidade,
                NumberStyles.Number,
                culturaQuantidade,
                out var quantidade))
        {
            ModelState.AddModelError(nameof(modelo.Quantidade), "Informe uma quantidade válida maior que zero.");
        }
        else if (quantidade <= 0)
        {
            ModelState.AddModelError(nameof(modelo.Quantidade), "A quantidade deve ser maior que zero.");
        }

        if (!ModelState.IsValid)
        {
            modelo.Pecas = movimentacaoService.ListarPecasDisponiveis();
            return View(acao, modelo);
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
        {
            return Forbid();
        }

        try
        {
            var resultado = tipo == TipoMovimentacao.ENTRADA
                ? movimentacaoService.RegistrarEntrada(
                    modelo.PecaId,
                    quantidade,
                    usuarioId,
                    modelo.Observacao,
                    modelo.PrecoUnitarioCompra)
                : movimentacaoService.RegistrarSaida(modelo.PecaId, quantidade, usuarioId, modelo.Observacao);

            var peca = resultado.Movimentacao.Peca;
            TempData["MensagemSucesso"] =
                $"{(tipo == TipoMovimentacao.ENTRADA ? "Entrada" : "Saída")} registrada com sucesso. " +
                $"Novo saldo: {peca.QuantidadeAtual.ToString("0.###", CulturaPtBr)} {peca.UnidadeMedida}. " +
                $"Valor total: {resultado.Movimentacao.ValorTotal.ToString("C2", CulturaPtBr)}.";
            TempData["AlertaEstoqueBaixo"] = resultado.AlertaEstoqueBaixo;
            return RedirectToAction(acao);
        }
        catch (InvalidOperationException excecao)
        {
            ModelState.AddModelError(string.Empty, excecao.Message);
            modelo.Pecas = movimentacaoService.ListarPecasDisponiveis();
            return View(acao, modelo);
        }
        catch (ArgumentOutOfRangeException excecao)
        {
            var campo = tipo == TipoMovimentacao.ENTRADA && modelo.PrecoUnitarioCompra.HasValue
                ? nameof(modelo.PrecoUnitarioCompra)
                : nameof(modelo.Quantidade);
            ModelState.AddModelError(campo, excecao.Message);
            modelo.Pecas = movimentacaoService.ListarPecasDisponiveis();
            return View(acao, modelo);
        }
    }

    private MovimentacaoFormularioViewModel CriarModelo() =>
        new()
        {
            Pecas = movimentacaoService.ListarPecasDisponiveis(),
            MensagemSucesso = TempData["MensagemSucesso"] as string,
            AlertaEstoqueBaixo = TempData["AlertaEstoqueBaixo"] as bool? == true
        };
}
