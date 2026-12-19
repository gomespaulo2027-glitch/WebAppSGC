using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace SGC.ApplicationCore.Tests
{
    public class WebSecurityIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public WebSecurityIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Dashboard_redirects_anonymous_users_to_login()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            var response = await client.GetAsync("/");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/Login", response.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Client_records_redirect_anonymous_users_to_login()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            var response = await client.GetAsync("/Clientes/Index");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/Login", response.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Login_page_is_available_without_authentication()
        {
            using var factory = CreateConfiguredFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/Account/Login");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        private WebApplicationFactory<Program> CreateConfiguredFactory()
        {
            return _factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=WebAppSGC_IntegrationTests;User Id=sa;Password=NotARealPassword123!;TrustServerCertificate=True;"
                    });
                });
            });
        }
    }
}
