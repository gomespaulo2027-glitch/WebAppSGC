using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SCG.UI.Web.Data;
using SGC.Infrastructure.Data;
using Xunit;

namespace SGC.Infrastructure.Integration.Tests
{
    public class LegacyMigrationIntegrationTests
    {
        [Fact]
        public async Task Identity_and_CRM_migration_chains_apply_to_SQL_Server()
        {
            var connectionString = Environment.GetEnvironmentVariable("SGC_TEST_SQLSERVER");
            Assert.False(string.IsNullOrWhiteSpace(connectionString), "SGC_TEST_SQLSERVER must point to an isolated disposable SQL Server database.");

            var identityOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(connectionString)
                .Options;
            var crmOptions = new DbContextOptionsBuilder<ClienteContext>()
                .UseSqlServer(connectionString)
                .Options;

            await using var identity = new ApplicationDbContext(identityOptions);
            await identity.Database.MigrateAsync();

            await using var crm = new ClienteContext(crmOptions);
            await crm.Database.MigrateAsync();

            Assert.Empty(await identity.Database.GetPendingMigrationsAsync());
            Assert.Empty(await crm.Database.GetPendingMigrationsAsync());

            var applied = await crm.Database.GetAppliedMigrationsAsync();
            Assert.Contains(applied, migration => migration.Contains("Inicio", StringComparison.Ordinal));
            Assert.Contains(applied, migration => migration.Contains("CreateIdentitySchema", StringComparison.Ordinal));
        }
    }
}
