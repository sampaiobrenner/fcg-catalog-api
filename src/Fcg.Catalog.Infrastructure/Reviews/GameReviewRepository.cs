using Fcg.Catalog.Domain.Reviews;
using MongoDB.Driver;

namespace Fcg.Catalog.Infrastructure.Reviews;

internal sealed class GameReviewRepository : IGameReviewRepository
{
    private readonly IMongoCollection<GameReviewPersistenceModel> _reviews;

    public GameReviewRepository(IMongoCollection<GameReviewPersistenceModel> reviews) => _reviews = reviews;

    public async Task<GameReview> SaveAsync(GameReview review, CancellationToken cancellationToken)
    {
        var model = review.PersistenceModel;

        var update = Builders<GameReviewPersistenceModel>.Update
            .SetOnInsert(document => document.Id, model.Id)
            .Set(document => document.UserName, model.UserName)
            .Set(document => document.Rating, model.Rating)
            .Set(document => document.Comment, model.Comment)
            .Set(document => document.Tags, model.Tags)
            .Set(document => document.CreatedAt, model.CreatedAt);

        var saved = await _reviews.FindOneAndUpdateAsync<GameReviewPersistenceModel>(
            document => document.GameId == model.GameId && document.UserId == model.UserId,
            update,
            new FindOneAndUpdateOptions<GameReviewPersistenceModel> { IsUpsert = true, ReturnDocument = ReturnDocument.After },
            cancellationToken);

        return new GameReview(saved);
    }
}
