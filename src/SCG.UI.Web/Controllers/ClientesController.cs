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
        private const int PageSize = 20;
        private const int MaxSearchLength = 200;

        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public IActionResult Index([FromQuery] string pesquisa, [FromQuery] int pagina = 1)
        {
            if (pesquisa != null && pesquisa.Length > MaxSearchLength)
            {
                ModelState.AddModelError(
                    nameof(pesquisa),
                    "A pesquisa não pode ultrapassar 200 caracteres.");
                return BadRequest(ModelState);
            }

            pesquisa = string.IsNullOrWhiteSpace(pesquisa) ? null : pesquisa.Trim();

            var totalRegistos = _clienteService.Contar(pesquisa);
            var totalPaginas = totalRegistos == 0
                ? 1
                : (int)System.Math.Ceiling(totalRegistos / (double)PageSize);

            pagina = pagina < 1 ? 1 : pagina;
            pagina = pagina > totalPaginas ? totalPaginas : pagina;

            var clientes = _clienteService.ObterPagina(
                pesquisa,
                (pagina - 1) * PageSize,
                PageSize);

            var model = new ClientesIndexViewModel
            {
                Pesquisa = pesquisa,
                TotalRegistos = totalRegistos,
                PaginaAtual = pagina,
                TotalPaginas = totalPaginas,
                Clientes = clientes.Select(cliente => new ClienteListItemViewModel
                {
                    Id = cliente.ClienteId,
                    Nome = cliente.Nome
                }).ToList()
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
