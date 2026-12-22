using MediatR;

namespace Fcg.Catalog.Application.Reviews.SubmitReview;

public sealed record SubmitReviewCommand(Guid GameId, int Rating, string? Comment, IReadOnlyCollection<string>? Tags) : IRequest<GameReviewResponse>;
