using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.UI.Web.Authorization;
using SCG.UI.Web.Models;
using SGC.ApplicationCore.Interfaces.Services;

namespace SCG.UI.Web.Controllers
{
    [Authorize(Policy = AuthorizationPolicies.ClientsRead)]
    public class ClientesController : Controller
    {
        private const int TamanhoPagina = 20;
        private const int TamanhoMaximoPesquisa = 200;

        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public IActionResult Index(string pesquisa, int pagina = 1)
        {
            pesquisa = pesquisa?.Trim();

            if (pesquisa?.Length > TamanhoMaximoPesquisa)
            {
                ModelState.AddModelError(
                    nameof(pesquisa),
                    $"A pesquisa não pode exceder {TamanhoMaximoPesquisa} caracteres.");

                return View(new ClientesIndexViewModel
                {
                    Pesquisa = pesquisa,
                    PaginaAtual = 1,
                    TotalPaginas = 0,
                    TotalRegistros = 0
                });
            }

            var totalRegistros = _clienteService.Contar(pesquisa);
            var totalPaginas = (int)System.Math.Ceiling(totalRegistros / (double)TamanhoPagina);
            var paginaAtual = totalPaginas == 0
                ? 1
                : System.Math.Clamp(pagina, 1, totalPaginas);

            var clientes = _clienteService.ObterPagina(
                pesquisa,
                (paginaAtual - 1) * TamanhoPagina,
                TamanhoPagina);

            var model = new ClientesIndexViewModel
            {
                Pesquisa = pesquisa,
                Clientes = clientes
                    .Select(cliente => new ClienteListItemViewModel
                    {
                        Id = cliente.ClienteId,
                        Nome = cliente.Nome
                    })
                    .ToList(),
                TotalRegistros = totalRegistros,
                PaginaAtual = paginaAtual,
                TotalPaginas = totalPaginas
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Detalhes(int id)
        {
            var cliente = _clienteService.ObterPorId(id);
            if (cliente == null) return NotFound();

            return View(new ClienteDetailsViewModel
            {
                Id = cliente.ClienteId,
                Nome = cliente.Nome
            });
        }
    }
}