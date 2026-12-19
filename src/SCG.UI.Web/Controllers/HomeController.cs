using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.UI.Web.Models;
using SGC.ApplicationCore.Interfaces.Services;

namespace SCG.UI.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IClienteService _clienteService;

        public HomeController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [Authorize]
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalClientes = _clienteService.ObterTodos().Count()
            };

            return View(model);
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
