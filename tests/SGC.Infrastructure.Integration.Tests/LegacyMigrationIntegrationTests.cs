using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SCG.UI.Web.Data;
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
        public async Task Identity_and_CRM_historical_migrations_apply_to_SQL_Server()
        {
            var connectionString = Environment.GetEnvironmentVariable("SGC_TEST_SQLSERVER");
            Assert.False(string.IsNullOrWhiteSpace(connectionString), "SGC_TEST_SQLSERVER must point to an isolated disposable SQL Server database.");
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
            await identity.Database.MigrateAsync();
            await crm.Database.MigrateAsync();
            Assert.Empty(await identity.Database.GetPendingMigrationsAsync());
            Assert.Empty(await crm.Database.GetPendingMigrationsAsync());
            var applied = await crm.Database.GetAppliedMigrationsAsync();
            Assert.Contains(applied, migration => migration.Contains("Inicio", StringComparison.Ordinal));
            Assert.Contains(applied, migration => migration.Contains("CreateIdentitySchema", StringComparison.Ordinal));
        }
    }
}
