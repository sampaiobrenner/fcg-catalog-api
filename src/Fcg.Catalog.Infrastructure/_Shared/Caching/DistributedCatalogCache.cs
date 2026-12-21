using System.Text.Json;
using Fcg.Catalog.Application._Shared.Caching;
using Microsoft.Extensions.Caching.Distributed;

namespace Fcg.Catalog.Infrastructure._Shared.Caching;

/// <summary>
/// Cache no Redis via <see cref="IDistributedCache"/>. A chave inclui a versao do catalogo: invalidar e trocar a
/// versao, e as entradas antigas expiram pelo TTL. O TTL curto existe porque promocoes comecam e terminam por horario.
/// </summary>
internal sealed class DistributedCatalogCache : ICatalogCache
{
    private const string VersionKey = "catalog:version";
    private const string InitialVersion = "0";

    private static readonly DistributedCacheEntryOptions EntryOptions = new() { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60) };

    private readonly IDistributedCache _cache;

    public DistributedCatalogCache(IDistributedCache cache) => _cache = cache;

    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken)
    {
        var version = await _cache.GetStringAsync(VersionKey, cancellationToken) ?? InitialVersion;
        var versionedKey = $"catalog:{version}:{key}";

        var cached = await _cache.GetStringAsync(versionedKey, cancellationToken);
        if (cached is not null)
            return JsonSerializer.Deserialize<T>(cached)!;

        var value = await factory(cancellationToken);
        await _cache.SetStringAsync(versionedKey, JsonSerializer.Serialize(value), EntryOptions, cancellationToken);
        return value;
    }

    public Task InvalidateAsync(CancellationToken cancellationToken)
        => _cache.SetStringAsync(VersionKey, Guid.CreateVersion7().ToString("N"), new DistributedCacheEntryOptions(), cancellationToken);
}
