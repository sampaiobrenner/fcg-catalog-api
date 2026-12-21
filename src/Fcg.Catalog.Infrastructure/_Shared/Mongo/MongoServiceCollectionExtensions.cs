using Fcg.Catalog.Domain._Shared.Models;
using Fcg.Catalog.Domain.Reviews;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Fcg.Catalog.Infrastructure._Shared.Mongo;

internal static class MongoServiceCollectionExtensions
{
    private const string DefaultDatabase = "fcg_catalog";
    private const string ReviewsCollection = "game_reviews";

    public static IServiceCollection AddMongo(this IServiceCollection services, string connectionString)
    {
        ConventionRegistry.Register("fcg", new ConventionPack { new CamelCaseElementNameConvention() }, type => type.Namespace?.StartsWith("Fcg.", StringComparison.Ordinal) == true);
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        BsonClassMap.TryRegisterClassMap<PersistenceModelBase>(map =>
        {
            map.AutoMap();
            map.MapIdMember(model => model.Id);
        });

        var url = new MongoUrl(connectionString);
        services.AddSingleton<IMongoClient>(_ => new MongoClient(url));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoClient>()
            .GetDatabase(url.DatabaseName ?? DefaultDatabase)
            .GetCollection<GameReviewPersistenceModel>(ReviewsCollection));

        return services;
    }
}
