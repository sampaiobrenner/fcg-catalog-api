using Fcg.Catalog.Application._Shared.Caching;
using Fcg.Catalog.Application._Shared.Contexts;
using Fcg.Catalog.Application._Shared.Exceptions;
using Fcg.Catalog.Application.Properties;
using Fcg.Catalog.Domain.Games;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fcg.Catalog.Application.Games.GetGameById;

internal sealed class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameResponse>
{
    private readonly ICatalogDbContext _context;
    private readonly ICatalogCache _cache;

    public GetGameByIdQueryHandler(ICatalogDbContext context, ICatalogCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public Task<GameResponse> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
        => _cache.GetOrCreateAsync($"game:{request.Id}", token => LoadAsync(request, token), cancellationToken);

    private async Task<GameResponse> LoadAsync(GetGameByIdQuery request, CancellationToken cancellationToken)
        => await _context.DataSet<GamePersistenceModel>()
               .Where(game => game.Id == request.Id)
               .Select(game => new GameResponse(
                   game.Id,
                   game.Title,
                   game.Description,
                   game.Genre,
                   game.Price,
                   game.ReleaseDate,
                   game.Active,
                   game.CreatedAt))
               .FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(ApplicationResources.Jogo, request.Id);
}
