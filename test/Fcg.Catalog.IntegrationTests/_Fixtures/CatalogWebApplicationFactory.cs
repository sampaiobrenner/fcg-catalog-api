using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace Fcg.Catalog.IntegrationTests._Fixtures;

public sealed class CatalogWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Port=5432;Database=fcg_integration_tests;Username=test;Password=test");
        builder.UseSetting("ConnectionStrings:Redis", "localhost:6379");
        builder.UseSetting("ConnectionStrings:Mongo", "mongodb://localhost:27017/fcg_catalog");
        builder.UseSetting("Database:ApplyMigrationsOnStartup", "false");
        builder.UseSetting("Jwt:Key", new string('k', 32));

        builder.ConfigureTestServices(services => services.AddMassTransitTestHarness());
    }
}
