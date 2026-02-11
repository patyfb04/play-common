using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Play.Common.Entities;
using Play.Common.Settings;

namespace Play.Common.Repositories
{
    public static partial class Extensions
    {
        public static IServiceCollection AddCosmosDb(this IServiceCollection services)
        {
            services.AddSingleton(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
                return new MongoClient(settings.ConnectionString);
            });

            services.AddSingleton(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
                var client = sp.GetRequiredService<MongoClient>();
                return client.GetDatabase(settings.DatabaseName);
            });

            return services;
        }

        public static IServiceCollection AddCosmosRepository<T>(
            this IServiceCollection services,
            string collectionName
        ) where T : IEntity
        {
            services.AddSingleton<IRepository<T>>(sp =>
            {
                var database = sp.GetRequiredService<IMongoDatabase>();
                return new MongoRepository<T>(database, collectionName);
            });

            return services;
        }
    }
}