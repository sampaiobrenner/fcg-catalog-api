namespace Fcg.Catalog.Application._Shared.Caching;

/// <summary>Cache das leituras do catalogo. Qualquer escrita em jogos ou promocoes invalida tudo de uma vez.</summary>
public interface ICatalogCache
{
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken);

    Task InvalidateAsync(CancellationToken cancellationToken);
}
