using Fcg.Catalog.Application._Shared.ReadQueries;
using MediatR;

namespace Fcg.Catalog.Application.Reviews.ListReviews;

internal sealed class ListReviewsQueryHandler : IRequestHandler<ListReviewsQuery, GameReviewsResponse>
{
    private readonly IGameReviewReadQueries _readQueries;

    public ListReviewsQueryHandler(IGameReviewReadQueries readQueries) => _readQueries = readQueries;

    public Task<GameReviewsResponse> Handle(ListReviewsQuery request, CancellationToken cancellationToken)
        => _readQueries.GetByGameAsync(request.GameId, cancellationToken);
}
