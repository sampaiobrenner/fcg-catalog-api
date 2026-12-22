using Fcg.Catalog.Application.Reviews.ListReviews;

namespace Fcg.Catalog.Application._Shared.ReadQueries;

public interface IGameReviewReadQueries
{
    Task<GameReviewsResponse> GetByGameAsync(Guid gameId, CancellationToken cancellationToken);
}
