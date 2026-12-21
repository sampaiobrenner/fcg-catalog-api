using Fcg.Catalog.Domain._Shared.Models;

namespace Fcg.Catalog.Domain.Reviews;

/// <summary>Documento da colecao <c>game_reviews</c> (MongoDB). Nao e mapeado pelo EF Core.</summary>
public sealed class GameReviewPersistenceModel : PersistenceModelBase
{
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public List<string> Tags { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
