using System.Net.Http.Json;
using Fcg.Catalog.Application.Games;
using Fcg.Catalog.Application.Games.SearchGames;
using Fcg.Catalog.Domain.Games;
using Fcg.Catalog.IntegrationTests._Fixtures;
using Microsoft.EntityFrameworkCore;

namespace Fcg.Catalog.IntegrationTests.WebApi.Games;

[Collection(CatalogApiCollection.Name)]
public class GamesCacheTests
{
    private readonly CatalogApiFactory _factory;
    private readonly HttpClient _admin;
    private readonly HttpClient _client;

    public GamesCacheTests(CatalogApiFactory factory)
    {
        _factory = factory;
        _admin = factory.CreateAdminClient();
        _client = factory.CreateAnonymousClient();
    }

    [Fact]
    public async Task SearchEGetById_DevemResponderDoRedis_AteUmaEscritaPelaApi()
    {
        var game = await _admin.CreateGameAsync(10m);
        (await SearchPriceAsync(game)).Should().Be(10m);
        (await DetailPriceAsync(game)).Should().Be(10m);

        // Altera direto no PostgreSQL, sem passar pela API: o cache nao fica sabendo.
        await _factory.ExecuteDbAsync(context => context.Set<GamePersistenceModel>()
            .Where(model => model.Id == game.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(model => model.Price, 99m)));

        (await SearchPriceAsync(game)).Should().Be(10m);
        (await DetailPriceAsync(game)).Should().Be(10m);

        await _admin.PutAsJsonAsync($"/api/v1/games/{game.Id}", new { title = game.Title, description = "d", genre = game.Genre, price = 15m });

        (await SearchPriceAsync(game)).Should().Be(15m);
        (await DetailPriceAsync(game)).Should().Be(15m);
    }

    [Fact]
    public async Task Search_DeveRefletirPromocao_QuandoCriadaEDesativada()
    {
        var game = await _admin.CreateGameAsync(100m);
        (await SearchPriceAsync(game)).Should().Be(100m);

        var promotion = await _admin.CreatePromotionAsync(50m, game.Id);
        (await SearchPriceAsync(game)).Should().Be(50m);

        await _admin.DeleteAsync($"/api/v1/promotions/{promotion.Id}");
        (await SearchPriceAsync(game)).Should().Be(100m);
    }

    private async Task<decimal> SearchPriceAsync(GameResponse game)
        => (await (await _client.GetAsync($"/api/v1/games?genre={game.Genre}")).ReadAsAsync<List<GameCatalogItemResponse>>()).Single().EffectivePrice;

    private async Task<decimal> DetailPriceAsync(GameResponse game)
        => (await (await _client.GetAsync($"/api/v1/games/{game.Id}")).ReadAsAsync<GameResponse>()).Price;
}
