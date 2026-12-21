using Fcg.Catalog.Application.Reviews.ListReviews;
using Fcg.Catalog.WebApi._Shared.Endpoints;
using MediatR;

namespace Fcg.Catalog.WebApi.Reviews.ListReviews;

internal sealed class ListReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/games/{id:guid}/reviews", async (Guid id, ISender sender, CancellationToken cancellationToken)
                => Results.Ok(await sender.Send(new ListReviewsQuery(id), cancellationToken)))
            .AllowAnonymous()
            .WithTags(EndpointTags.Reviews)
            .WithName("ListReviews")
            .WithSummary("Media, total e avaliacoes mais recentes de um jogo.")
            .Produces<GameReviewsResponse>();
    }
}
