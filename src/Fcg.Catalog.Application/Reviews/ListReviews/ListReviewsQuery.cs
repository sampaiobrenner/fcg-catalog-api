using MediatR;

namespace Fcg.Catalog.Application.Reviews.ListReviews;

public sealed record ListReviewsQuery(Guid GameId) : IRequest<GameReviewsResponse>;
