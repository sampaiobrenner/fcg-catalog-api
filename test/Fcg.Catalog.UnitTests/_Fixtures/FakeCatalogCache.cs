using Fcg.Catalog.Application._Shared.Caching;

namespace Fcg.Catalog.UnitTests._Fixtures;

/// <summary>Cache em memoria que conta as invalidacoes.</summary>
internal sealed class FakeCatalogCache : ICatalogCache
{
    private readonly Dictionary<string, object?> _entries = [];

    public int Invalidations { get; private set; }

    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken)
    {
        if (_entries.TryGetValue(key, out var cached))
            return (T)cached!;

        var value = await factory(cancellationToken);
        _entries[key] = value;
        return value;
    }

    public Task InvalidateAsync(CancellationToken cancellationToken)
    {
        Invalidations++;
        _entries.Clear();
        return Task.CompletedTask;
    }
}
