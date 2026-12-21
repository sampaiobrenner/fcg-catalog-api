namespace Fcg.Catalog.Application.Reviews.ListReviews;

/// <summary>Media e total consideram todas as avaliacoes; a lista traz somente as mais recentes.</summary>
public sealed record GameReviewsResponse(Guid GameId, double AverageRating, long Total, IReadOnlyCollection<GameReviewResponse> Reviews);
