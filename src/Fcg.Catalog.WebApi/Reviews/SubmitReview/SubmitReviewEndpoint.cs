using Fcg.Catalog.Application.Reviews;
using Fcg.Catalog.Application.Reviews.SubmitReview;
using Fcg.Catalog.WebApi._Shared.Endpoints;
using MediatR;

namespace Fcg.Catalog.WebApi.Reviews.SubmitReview;

internal sealed class SubmitReviewEndpoint : IEndpoint
{
    public sealed record SubmitReviewRequest(int Rating, string? Comment, IReadOnlyCollection<string>? Tags);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/games/{id:guid}/reviews", async (Guid id, SubmitReviewRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var review = await sender.Send(new SubmitReviewCommand(id, request.Rating, request.Comment, request.Tags), cancellationToken);
                return Results.Created($"/api/v1/games/{id}/reviews", review);
            })
            .RequireAuthorization()
            .WithTags(EndpointTags.Reviews)
            .WithName("SubmitReview")
            .WithSummary("Avalia um jogo da biblioteca do usuario (substitui a avaliacao anterior).")
            .Produces<GameReviewResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
