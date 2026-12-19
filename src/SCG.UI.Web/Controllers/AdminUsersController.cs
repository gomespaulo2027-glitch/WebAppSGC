using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCG.UI.Web.Authorization;
using SCG.UI.Web.Data;
using SCG.UI.Web.Models;

namespace SCG.UI.Web.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class AdminUsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly ApplicationDbContext _db;
        private readonly ILogger<AdminUsersController> _logger;

        public AdminUsersController(UserManager<ApplicationUser> users, ApplicationDbContext db,
            ILogger<AdminUsersController> logger)
        {
            _users = users;
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _users.Users.OrderBy(user => user.Email).ToListAsync();
            var rows = users.Select(async user => new AdminUserRoleRowViewModel
            {
                Id = user.Id,
                Email = user.Email,
                CurrentRole = (await _users.GetRolesAsync(user))
                    .FirstOrDefault(role => RoleNames.All.Contains(role)) ?? "(sem função)",
                AvailableRoles = RoleNames.All
            });
            return View(await Task.WhenAll(rows));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRole(string userId, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId) || !RoleNames.All.Contains(roleName))
                return BadRequest();

            var target = await _users.FindByIdAsync(userId);
            if (target == null)
                return NotFound();

            // Serialize the last-administrator check with role changes to prevent two
            // concurrent requests from removing the final administrator.
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var currentRoles = await _users.GetRolesAsync(target);
            if (currentRoles.Contains(RoleNames.Admin) && roleName != RoleNames.Admin)
            {
                var administrators = await _users.GetUsersInRoleAsync(RoleNames.Admin);
                if (administrators.Count <= 1)
                {
                    await transaction.RollbackAsync();
                    TempData["AdminUsersError"] = "Não é permitido remover a função do último administrador.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var managedRoles = currentRoles.Where(role => RoleNames.All.Contains(role)).ToArray();
            if (managedRoles.Length > 0)
            {
                var remove = await _users.RemoveFromRolesAsync(target, managedRoles);
                if (!remove.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["AdminUsersError"] = "Não foi possível actualizar as funções do utilizador.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var add = await _users.AddToRoleAsync(target, roleName);
            if (!add.Succeeded)
            {
                await transaction.RollbackAsync();
                TempData["AdminUsersError"] = "Não foi possível atribuir a função seleccionada.";
                return RedirectToAction(nameof(Index));
            }

            await transaction.CommitAsync();
            _logger.LogWarning("O administrador {AdminId} alterou a função do utilizador {TargetUserId} para {RoleName}.",
                _users.GetUserId(User), target.Id, roleName);
            TempData["AdminUsersStatus"] = "Função actualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
