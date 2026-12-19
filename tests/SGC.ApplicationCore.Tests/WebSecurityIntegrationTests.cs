using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SCG.UI.Web.Authorization;
using Xunit;

namespace SGC.ApplicationCore.Tests
{
    public class WebSecurityIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        public WebSecurityIntegrationTests(WebApplicationFactory<Program> factory) { _factory = factory; }

        [Fact]
        public async Task Dashboard_redirects_anonymous_users_to_login()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var response = await client.GetAsync("/");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
        }

        [Fact]
        public async Task Client_records_redirect_anonymous_users_to_login()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var response = await client.GetAsync("/Clientes/Index");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
        }

        [Fact]
        public async Task Registration_is_disabled_outside_Development()
        {
            using var factory = CreateConfiguredFactory("Production");
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var response = await client.GetAsync("/Account/Register");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Production_login_page_does_not_advertise_public_registration()
        {
            using var factory = CreateConfiguredFactory("Production");
            using var client = factory.CreateClient();
            var response = await client.GetAsync("/Account/Login");
            var html = await response.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain("Register as a new user?", html);
            Assert.DoesNotContain(">Register<", html);
        }

        [Fact]
        public async Task Operations_role_can_access_dashboard_but_not_clients()
        {
            using var factory = CreateConfiguredFactory();
            var provider = factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();
            var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
            var principal = CreateRolePrincipal(RoleNames.Operations);
            var dashboard = await provider.GetPolicyAsync(AuthorizationPolicies.DashboardAccess);
            var clients = await provider.GetPolicyAsync(AuthorizationPolicies.ClientsRead);
            Assert.True((await authorization.AuthorizeAsync(principal, null, dashboard)).Succeeded);
            Assert.False((await authorization.AuthorizeAsync(principal, null, clients)).Succeeded);
        }

        [Fact]
        public async Task Commercial_role_can_read_clients()
        {
            using var factory = CreateConfiguredFactory();
            var provider = factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();
            var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
            var principal = CreateRolePrincipal(RoleNames.Commercial);
            var clients = await provider.GetPolicyAsync(AuthorizationPolicies.ClientsRead);
            Assert.True((await authorization.AuthorizeAsync(principal, null, clients)).Succeeded);
        }

        [Fact]
        public async Task Login_page_is_available_without_authentication()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient();
            var response = await client.GetAsync("/Account/Login");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        private static ClaimsPrincipal CreateRolePrincipal(string role)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "policy-test-user"),
                new Claim(ClaimTypes.Role, role)
            }, "PolicyTest");
            return new ClaimsPrincipal(identity);
        }

        private WebApplicationFactory<Program> CreateConfiguredFactory(string environment = "Development")
        {
            return _factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=WebAppSGC_IntegrationTests;Integrated Security=True;TrustServerCertificate=True;"
                    });
                });
            });
        }
    }
}
