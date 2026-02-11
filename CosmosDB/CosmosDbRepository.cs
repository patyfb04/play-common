using DnsClient.Internal;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Play.Common.Entities;
using Serilog;
using SharpCompress.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;


namespace Play.Common.Repositories
{
    public class CosmosRepository<T> : IRepository<T> where T : IEntity
    {
        private readonly Container _container;
        private readonly ILogger _logger;

        public CosmosRepository(Container container, Microsoft.Extensions.Logging.ILoggerFactory loggerFactory)
        {
            _container = container;
            _logger = loggerFactory.CreateLogger(typeof(T).Name);
        }

        public async Task<IReadOnlyCollection<T>> GetAllAsync()
        {
            try
            {
                var query = _container.GetItemQueryIterator<T>("SELECT * FROM c");
                var results = new List<T>();

                while (query.HasMoreResults)
                {
                    var response = await query.ReadNextAsync();
                    results.AddRange(response);
                }

                return results;
            }
            catch (CosmosException ex)
            {
                _logger.LogError(ex, "CosmosDB error in GetAllAsync");
                throw;
            }
        }

        public async Task<T> GetAsync(Guid id)
        {
            try
            {
                var response = await _container.ReadItemAsync<T>(
                    id.ToString(),
                    new PartitionKey(id.ToString())
                );

                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return default;
            }
            catch (CosmosException ex)
            {
                _logger.LogError(ex, "CosmosDB error in GetAsync");
                throw;
            }
        }

        public async Task CreateAsync(T entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                await _container.CreateItemAsync(
                    entity,
                    new PartitionKey(entity.Id.ToString())
                );
            }
            catch (CosmosException ex)
            {
                _logger.LogError(ex, "CosmosDB error in CreateAsync");
                throw;
            }
        }

        public async Task UpdateAsync(T entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                await _container.UpsertItemAsync(
                    entity,
                    new PartitionKey(entity.Id.ToString())
                );
            }
            catch (CosmosException ex)
            {
                _logger.LogError(ex, "CosmosDB error in UpdateAsync");
                throw;
            }
        }

        public async Task RemoveAsync(Guid id)
        {
            try
            {
                await _container.DeleteItemAsync<T>(
                    id.ToString(),
                    new PartitionKey(id.ToString())
                );
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return;
            }
            catch (CosmosException ex)
            {
                _logger.LogError(ex, "CosmosDB error in RemoveAsync");
                throw;
            }
        }

        public async Task<IReadOnlyCollection<T>> GetAllAsync(Expression<Func<T, bool>> filter)
        {
            // Cosmos does NOT support expression trees like Mongo.
            // You must translate the expression to SQL or reject it.
            throw new NotSupportedException("CosmosDB does not support expression filters. Use SQL queries instead.");
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> filter)
        {
            throw new NotSupportedException("CosmosDB does not support expression filters. Use SQL queries instead.");
        }

        public async Task<IReadOnlyCollection<T>> GetAllAsync(FilterDefinition<T> filter)
        {
            throw new NotSupportedException("CosmosDB does not support Mongo-style filters.");
        }
    }
}
