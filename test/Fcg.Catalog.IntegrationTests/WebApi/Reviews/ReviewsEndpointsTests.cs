using System.Net;
using System.Net.Http.Json;
using Fcg.Catalog.Application.Reviews;
using Fcg.Catalog.Application.Reviews.ListReviews;
using Fcg.Catalog.Domain.Library;
using Fcg.Catalog.IntegrationTests._Fixtures;

namespace Fcg.Catalog.IntegrationTests.WebApi.Reviews;

[Collection(CatalogApiCollection.Name)]
public class ReviewsEndpointsTests
{
    private readonly CatalogApiFactory _factory;

    public ReviewsEndpointsTests(CatalogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Post_DeveGravarNoMongo_ESubstituirAvaliacaoDoMesmoUsuario()
    {
        var gameId = await CreateGameAsync();
        var ana = await CreateOwnerAsync(gameId);
        var bia = await CreateOwnerAsync(gameId);

        var first = await PostAsync(ana, gameId, 1);
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        var second = await PostAsync(ana, gameId, 5);
        (await second.ReadAsAsync<GameReviewResponse>()).Id.Should().Be((await first.ReadAsAsync<GameReviewResponse>()).Id);
        await PostAsync(bia, gameId, 4);

        var result = await ListAsync(gameId);

        result.Total.Should().Be(2);
        result.AverageRating.Should().Be(4.5);
        result.Reviews.Select(review => review.Rating).Should().Equal(4, 5);
        result.Reviews.Should().OnlyContain(review => review.GameId == gameId && review.Tags.Contains("rpg") && review.UserName == "Teste");
    }

    [Fact]
    public async Task Get_DeveRetornarVazio_QuandoSemAvaliacoes()
    {
        var result = await ListAsync(Guid.CreateVersion7());

        result.Total.Should().Be(0);
        result.Reviews.Should().BeEmpty();
    }

    [Fact]
    public async Task Post_DeveRecusar_QuandoSemPermissaoOuDadosInvalidos()
    {
        var gameId = await CreateGameAsync();
        var stranger = _factory.CreateUserClient(Guid.CreateVersion7());

        (await PostAsync(_factory.CreateAnonymousClient(), gameId, 5)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await PostAsync(stranger, gameId, 5)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await PostAsync(stranger, gameId, 6)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await PostAsync(stranger, Guid.CreateVersion7(), 5)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<Guid> CreateGameAsync() => (await _factory.CreateAdminClient().CreateGameAsync(25m)).Id;

    private async Task<HttpClient> CreateOwnerAsync(Guid gameId)
    {
        var userId = Guid.CreateVersion7();
        await _factory.ExecuteDbAsync(async context =>
        {
            context.Add(new LibraryItemPersistenceModel { UserId = userId, GameId = gameId, PricePaid = 25m, AcquiredAt = DateTime.UtcNow });
            await context.SaveChangesAsync();
        });
        return _factory.CreateUserClient(userId);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, Guid gameId, int rating)
        => client.PostAsJsonAsync($"/api/v1/games/{gameId}/reviews", new { rating, comment = "Muito bom", tags = new[] { "RPG" } });

    private async Task<GameReviewsResponse> ListAsync(Guid gameId)
        => await (await _factory.CreateAnonymousClient().GetAsync($"/api/v1/games/{gameId}/reviews")).ReadAsAsync<GameReviewsResponse>();
}
