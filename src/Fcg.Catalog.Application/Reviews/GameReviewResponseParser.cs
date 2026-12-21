using Fcg.Catalog.Application._Shared.Parsers;
using Fcg.Catalog.Domain.Reviews;

namespace Fcg.Catalog.Application.Reviews;

internal sealed class GameReviewResponseParser : Parser<GameReviewPersistenceModel, GameReviewResponse>
{
    protected override GameReviewResponse DoParse(GameReviewPersistenceModel source) => new(
        source.Id,
        source.GameId,
        source.UserName,
        source.Rating,
        source.Comment,
        source.Tags,
        source.CreatedAt);
}
