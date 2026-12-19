using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.UI.Web.Models;
using SGC.ApplicationCore.Interfaces.Services;

namespace SCG.UI.Web.Controllers
{
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public IActionResult Index(string pesquisa)
        {
            var clientes = string.IsNullOrWhiteSpace(pesquisa)
                ? _clienteService.ObterTodos()
                : _clienteService.Buscar(c => c.Nome != null && c.Nome.Contains(pesquisa));

            var model = new ClientesIndexViewModel
            {
                Pesquisa = pesquisa,
                Clientes = clientes
                    .OrderBy(c => c.Nome)
                    .Select(c => new ClienteListItemViewModel
                    {
                        Id = c.ClienteId,
                        Nome = c.Nome
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Detalhes(int id)
        {
            var cliente = _clienteService.ObterPorId(id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(new ClienteDetailsViewModel
            {
                Id = cliente.ClienteId,
                Nome = cliente.Nome
            });
        }
    }
}
