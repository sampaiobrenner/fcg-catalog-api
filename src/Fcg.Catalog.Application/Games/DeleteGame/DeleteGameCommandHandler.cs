using Fcg.Catalog.Application._Shared.Caching;
using Fcg.Catalog.Application._Shared.Contexts;
using Fcg.Catalog.Application._Shared.Exceptions;
using Fcg.Catalog.Application.Properties;
using Fcg.Catalog.Domain.Games;
using MediatR;

namespace Fcg.Catalog.Application.Games.DeleteGame;

internal sealed class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand>
{
    private readonly IGameRepository _games;
    private readonly ICatalogDbContext _context;
    private readonly ICatalogCache _cache;

    public DeleteGameCommandHandler(IGameRepository games, ICatalogDbContext context, ICatalogCache cache)
    {
        _games = games;
        _context = context;
        _cache = cache;
    }

    public async Task Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _games.GetByIdAsync(request.Id, cancellationToken)
                   ?? throw new NotFoundException(ApplicationResources.Jogo, request.Id);

        game.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);
        await _cache.InvalidateAsync(cancellationToken);
    }
}
