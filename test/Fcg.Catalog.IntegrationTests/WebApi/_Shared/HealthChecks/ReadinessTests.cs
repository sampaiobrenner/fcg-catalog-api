using System.Net;
using Fcg.Catalog.IntegrationTests._Fixtures;

namespace Fcg.Catalog.IntegrationTests.WebApi._Shared.HealthChecks;

[Collection(CatalogApiCollection.Name)]
public class ReadinessTests
{
    private readonly CatalogApiFactory _factory;

    public ReadinessTests(CatalogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Ready_DeveRetornarOk_QuandoPostgresEBusDisponiveis()
    {
        var response = await _factory.CreateAnonymousClient().GetAsync("/health/ready");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Metrics_DeveContarErrosTratados_ComStatusCodeERota()
    {
        var client = _factory.CreateAnonymousClient();
        await client.GetAsync($"/api/v1/games/{Guid.CreateVersion7()}");

        var metrics = await client.GetStringAsync("/metrics");

        metrics.Should().MatchRegex("http_requests_received_total\\{code=\"404\".*endpoint=\"/api/v1/games/\\{id:guid\\}\"");
    }
}
