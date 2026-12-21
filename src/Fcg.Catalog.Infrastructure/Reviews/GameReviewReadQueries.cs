using Fcg.Catalog.Application._Shared.Parsers;
using Fcg.Catalog.Application._Shared.ReadQueries;
using Fcg.Catalog.Application.Reviews;
using Fcg.Catalog.Application.Reviews.ListReviews;
using Fcg.Catalog.Domain.Reviews;
using MongoDB.Driver;

namespace Fcg.Catalog.Infrastructure.Reviews;

internal sealed class GameReviewReadQueries : IGameReviewReadQueries
{
    private const int MaxReviews = 50;

    private readonly IMongoCollection<GameReviewPersistenceModel> _reviews;
    private readonly IParser<GameReviewPersistenceModel, GameReviewResponse> _parser;

    public GameReviewReadQueries(IMongoCollection<GameReviewPersistenceModel> reviews, IParser<GameReviewPersistenceModel, GameReviewResponse> parser)
    {
        _reviews = reviews;
        _parser = parser;
    }

    public async Task<GameReviewsResponse> GetByGameAsync(Guid gameId, CancellationToken cancellationToken)
    {
        var summary = await _reviews.Aggregate()
            .Match(review => review.GameId == gameId)
            .Group(review => review.GameId, group => new { Average = group.Average(review => review.Rating), Total = group.LongCount() })
            .FirstOrDefaultAsync(cancellationToken);

        if (summary is null)
            return new GameReviewsResponse(gameId, 0, 0, []);

        var latest = await _reviews.Find(review => review.GameId == gameId)
            .SortByDescending(review => review.CreatedAt)
            .Limit(MaxReviews)
            .ToListAsync(cancellationToken);

        return new GameReviewsResponse(gameId, Math.Round(summary.Average, 2), summary.Total, latest.Select(review => _parser.Parse(review)!).ToList());
    }
}
