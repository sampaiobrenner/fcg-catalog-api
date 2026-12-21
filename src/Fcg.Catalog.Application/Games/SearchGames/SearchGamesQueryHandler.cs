using System.Text.Json;
using Fcg.Catalog.Application._Shared.Caching;
using Fcg.Catalog.Application._Shared.ReadQueries;
using MediatR;

namespace Fcg.Catalog.Application.Games.SearchGames;

internal sealed class SearchGamesQueryHandler : IRequestHandler<SearchGamesQuery, IReadOnlyCollection<GameCatalogItemResponse>>
{
    private readonly IGameReadQueries _readQueries;
    private readonly ICatalogCache _cache;

    public SearchGamesQueryHandler(IGameReadQueries readQueries, ICatalogCache cache)
    {
        _readQueries = readQueries;
        _cache = cache;
    }

    public Task<IReadOnlyCollection<GameCatalogItemResponse>> Handle(SearchGamesQuery request, CancellationToken cancellationToken)
    {
        var query = Normalize(request);
        return _cache.GetOrCreateAsync($"search:{JsonSerializer.Serialize(query)}", token => _readQueries.SearchCatalogAsync(query, token), cancellationToken);
    }

    private static SearchGamesQuery Normalize(SearchGamesQuery query) => query with
    {
        Title = string.IsNullOrWhiteSpace(query.Title) ? null : query.Title.Trim(),
        Genre = string.IsNullOrWhiteSpace(query.Genre) ? null : query.Genre.Trim(),
        Page = query.Page < 1 ? SearchGamesQuery.DefaultPage : query.Page,
        PageSize = query.PageSize is < 1 or > SearchGamesQuery.MaxPageSize ? SearchGamesQuery.DefaultPageSize : query.PageSize
    };
}
