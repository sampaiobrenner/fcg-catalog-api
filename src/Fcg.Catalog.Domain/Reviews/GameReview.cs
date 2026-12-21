using Fcg.Catalog.Domain._Shared.Exceptions;
using Fcg.Catalog.Domain._Shared.Models;
using Fcg.Catalog.Domain.Properties;

namespace Fcg.Catalog.Domain.Reviews;

/// <summary>Raiz de agregado: avaliacao de um jogo. Cada usuario tem no maximo uma por jogo (a nova substitui a anterior).</summary>
public sealed class GameReview : DomainModelBase<GameReviewPersistenceModel>, IAggregateRoot
{
    public const int MinRating = 1;
    public const int MaxRating = 5;

    public GameReview(GameReviewPersistenceModel persistenceModel) : base(persistenceModel)
    {
    }

    public static GameReview Create(Guid gameId, Guid userId, string? userName, int rating, string? comment, IEnumerable<string>? tags)
    {
        if (rating is < MinRating or > MaxRating)
            throw new BusinessException(string.Format(DomainResources.NotaInvalida, MinRating, MaxRating));

        return new GameReview(new GameReviewPersistenceModel
        {
            GameId = gameId,
            UserId = userId,
            UserName = userName?.Trim() ?? string.Empty,
            Rating = rating,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
            Tags = (tags ?? []).Where(tag => !string.IsNullOrWhiteSpace(tag)).Select(tag => tag.Trim().ToLowerInvariant()).Distinct().ToList(),
            CreatedAt = DateTime.UtcNow
        });
    }
}
