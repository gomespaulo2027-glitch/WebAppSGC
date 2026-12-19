using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SCG.UI.Web.Data;
using SCG.UI.Web.Models;
using SGC.Infrastructure.Data;
using Xunit;
using Xunit.Abstractions;

namespace SGC.Infrastructure.Integration.Tests
{
    public class LegacyMigrationIntegrationTests
    {
        private readonly ITestOutputHelper _output;
        public LegacyMigrationIntegrationTests(ITestOutputHelper output) { _output = output; }

        [Fact]
        public async Task Identity_and_CRM_migrations_apply_without_losing_legacy_identity_data()
        {
            var connectionString = Environment.GetEnvironmentVariable("SGC_TEST_SQLSERVER");
            Assert.False(string.IsNullOrWhiteSpace(connectionString),
                "SGC_TEST_SQLSERVER must point to an isolated disposable SQL Server database.");

            var identityOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connectionString).Options;
            var crmOptions = new DbContextOptionsBuilder<ClienteContext>().UseSqlServer(connectionString)
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)).Options;
            await using var identity = new ApplicationDbContext(identityOptions);
            await using var crm = new ClienteContext(crmOptions);

            var identityDrift = identity.Database.HasPendingModelChanges();
            var crmDrift = crm.Database.HasPendingModelChanges();
            _output.WriteLine("ApplicationDbContext pending model changes: {0}", identityDrift);
            _output.WriteLine("ClienteContext pending model changes: {0}", crmDrift);
            Assert.False(identityDrift, "The EF Core 10 Identity snapshot must match the current model after regeneration.");

            var baseline = identity.Database.GetMigrations().Single(migration =>
                migration.Contains("CreateIdentitySchema", StringComparison.Ordinal));
            await identity.Database.MigrateAsync(baseline);

            const string userId = "ef10-migration-user";
            const string roleId = "ef10-migration-role";
            identity.Users.Add(new ApplicationUser
            {
                Id = userId,
                UserName = "ef10-migration-user",
                NormalizedUserName = "EF10-MIGRATION-USER",
                Email = "ef10-migration-user@example.invalid",
                NormalizedEmail = "EF10-MIGRATION-USER@EXAMPLE.INVALID",
                EmailConfirmed = true,
                PhoneNumber = "+244900000000"
            });
            identity.Roles.Add(new IdentityRole
            {
                Id = roleId,
                Name = "MigrationSentinel",
                NormalizedName = "MIGRATIONSENTINEL"
            });
            identity.UserRoles.Add(new IdentityUserRole<string> { UserId = userId, RoleId = roleId });
            identity.UserClaims.Add(new IdentityUserClaim<string> { UserId = userId, ClaimType = "migration", ClaimValue = "user-claim" });
            identity.RoleClaims.Add(new IdentityRoleClaim<string> { RoleId = roleId, ClaimType = "migration", ClaimValue = "role-claim" });
            identity.UserLogins.Add(new IdentityUserLogin<string>
            {
                LoginProvider = "migration-sentinel",
                ProviderKey = "legacy-login",
                ProviderDisplayName = "Migration sentinel",
                UserId = userId
            });
            identity.UserTokens.Add(new IdentityUserToken<string>
            {
                UserId = userId,
                LoginProvider = "migration-sentinel",
                Name = "saved-marker",
                Value = "non-secret-marker"
            });
            await identity.SaveChangesAsync();

            await identity.Database.MigrateAsync();
            await crm.Database.MigrateAsync();
            Assert.Empty(await identity.Database.GetPendingMigrationsAsync());
            Assert.Empty(await crm.Database.GetPendingMigrationsAsync());

            var preservedUser = await identity.Users.SingleAsync(item => item.Id == userId);
            Assert.Equal("ef10-migration-user@example.invalid", preservedUser.Email);
            Assert.Equal("+244900000000", preservedUser.PhoneNumber);
            Assert.Equal(1, await identity.Roles.CountAsync(item => item.Id == roleId));
            Assert.Equal(1, await identity.UserRoles.CountAsync(item => item.UserId == userId && item.RoleId == roleId));
            Assert.Equal(1, await identity.UserClaims.CountAsync(item => item.UserId == userId));
            Assert.Equal(1, await identity.RoleClaims.CountAsync(item => item.RoleId == roleId));
            Assert.Equal(1, await identity.UserLogins.CountAsync(item => item.UserId == userId));
            Assert.Equal(1, await identity.UserTokens.CountAsync(item => item.UserId == userId));

            var applied = await crm.Database.GetAppliedMigrationsAsync();
            Assert.Contains(applied, migration => migration.Contains("Inicio", StringComparison.Ordinal));
            Assert.Contains(applied, migration => migration.Contains("CreateIdentitySchema", StringComparison.Ordinal));
        }
    }
}
