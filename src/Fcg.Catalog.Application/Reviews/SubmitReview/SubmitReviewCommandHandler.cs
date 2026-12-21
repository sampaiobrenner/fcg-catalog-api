using Fcg.Catalog.Application._Shared.Exceptions;
using Fcg.Catalog.Application._Shared.Parsers;
using Fcg.Catalog.Application._Shared.Security;
using Fcg.Catalog.Application.Properties;
using Fcg.Catalog.Domain.Games;
using Fcg.Catalog.Domain.Library;
using Fcg.Catalog.Domain.Reviews;
using MediatR;

namespace Fcg.Catalog.Application.Reviews.SubmitReview;

/// <summary>Avalia um jogo da biblioteca do usuario. Biblioteca e jogo ficam no PostgreSQL; a avaliacao, no MongoDB.</summary>
internal sealed class SubmitReviewCommandHandler : IRequestHandler<SubmitReviewCommand, GameReviewResponse>
{
    private readonly IGameRepository _games;
    private readonly ILibraryRepository _library;
    private readonly IGameReviewRepository _reviews;
    private readonly ICurrentUser _currentUser;
    private readonly IParser<GameReviewPersistenceModel, GameReviewResponse> _parser;

    public SubmitReviewCommandHandler(
        IGameRepository games,
        ILibraryRepository library,
        IGameReviewRepository reviews,
        ICurrentUser currentUser,
        IParser<GameReviewPersistenceModel, GameReviewResponse> parser)
    {
        _games = games;
        _library = library;
        _reviews = reviews;
        _currentUser = currentUser;
        _parser = parser;
    }

    public async Task<GameReviewResponse> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedException(ApplicationResources.UsuarioNaoAutenticado);

        if (await _games.GetByIdAsync(request.GameId, cancellationToken) is null)
            throw new NotFoundException(ApplicationResources.Jogo, request.GameId);

        if (!await _library.ExistsAsync(userId, request.GameId, cancellationToken))
            throw new ForbiddenException(ApplicationResources.JogoForaDaBiblioteca);

        var review = GameReview.Create(request.GameId, userId, _currentUser.Name, request.Rating, request.Comment, request.Tags);
        var saved = await _reviews.SaveAsync(review, cancellationToken);

        return _parser.Parse(saved.PersistenceModel)!;
    }
}
