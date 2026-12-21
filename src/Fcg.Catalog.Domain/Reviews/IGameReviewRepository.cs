namespace Fcg.Catalog.Domain.Reviews;

public interface IGameReviewRepository
{
    /// <summary>Grava a avaliacao, substituindo a anterior do mesmo usuario para o mesmo jogo.</summary>
    Task<GameReview> SaveAsync(GameReview review, CancellationToken cancellationToken);
}
