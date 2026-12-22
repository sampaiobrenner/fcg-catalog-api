namespace Fcg.Catalog.Application.Reviews;

public sealed record GameReviewResponse(
    Guid Id,
    Guid GameId,
    string UserName,
    int Rating,
    string? Comment,
    IReadOnlyCollection<string> Tags,
    DateTime CreatedAt);
