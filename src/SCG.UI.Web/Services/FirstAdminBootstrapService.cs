using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SCG.UI.Web.Authorization;
using SCG.UI.Web.Data;
using SCG.UI.Web.Models;

namespace SCG.UI.Web.Services
{
    public sealed class FirstAdminBootstrapService : IHostedService
    {
        private readonly IServiceProvider _services;
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<FirstAdminBootstrapService> _logger;

        public FirstAdminBootstrapService(IServiceProvider services, IConfiguration configuration,
            IHostEnvironment environment, ILogger<FirstAdminBootstrapService> logger)
        {
            _services = services;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (!_configuration.GetValue<bool>("BootstrapAdmin:Enabled")) return;
            if (!_environment.IsProduction())
                throw new InvalidOperationException("O bootstrap do administrador inicial só pode ser activado em Production.");

            var email = _configuration["BootstrapAdmin:Email"]?.Trim();
            var password = _configuration["BootstrapAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("BootstrapAdmin activo sem Email ou Password configurados por mecanismo secreto externo.");

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            foreach (var roleName in RoleNames.All)
            {
                if (await roles.RoleExistsAsync(roleName)) continue;
                var result = await roles.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded)
                    throw new InvalidOperationException("Falha ao preparar funções: " +
                        string.Join(", ", result.Errors.Select(error => error.Code)));
            }

            if (await users.Users.AnyAsync(cancellationToken))
            {
                await transaction.CommitAsync(cancellationToken);
                _logger.LogInformation("Bootstrap: funções verificadas; já existem utilizadores e nenhum administrador foi criado.");
                return;
            }

            var admin = new ApplicationUser { UserName = email, Email = email };
            var create = await users.CreateAsync(admin, password);
            if (!create.Succeeded)
                throw new InvalidOperationException("Falha ao criar administrador inicial: " +
                    string.Join(", ", create.Errors.Select(error => error.Code)));

            var assignment = await users.AddToRoleAsync(admin, RoleNames.Admin);
            if (!assignment.Succeeded)
                throw new InvalidOperationException("Falha ao atribuir função de administrador: " +
                    string.Join(", ", assignment.Errors.Select(error => error.Code)));

            await transaction.CommitAsync(cancellationToken);
            _logger.LogWarning("Primeiro administrador criado. Remova as variáveis BootstrapAdmin do ambiente do serviço.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
