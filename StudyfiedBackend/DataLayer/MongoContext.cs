using MongoDB.Driver;
using MongoDbGenericRepository.Attributes;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using StudyfiedBackend.Models;
using System.Reflection;

namespace StudyfiedBackend.DataLayer
{
    public class MongoContext : IMongoContext
    {
        private readonly MongoClient _client;
        private readonly IMongoDatabase _database;

        public MongoContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetValue<string>(ConfigKeys.MongoDbUri);
            _client = new MongoClient(connectionString);
            _database = _client.GetDatabase(configuration.GetValue<string>(ConfigKeys.MongoDbDatabaseName));
        }

        public MongoContext(MongoClient client, IMongoDatabase database)
        {
            _client = client;
            _database = database;
        }

        public IMongoRepository<T> GetRepository<T>() where T : class
        {
            return new MongoRepository<T>(GetCollection<T>());
        }

        // "My items" queries filter on the owner. CreateOne is a no-op if the index exists.
        public void CreateIndexes()
        {
            GetCollection<FlashCard>().Indexes.CreateOne(new CreateIndexModel<FlashCard>(Builders<FlashCard>.IndexKeys.Ascending(flashCard => flashCard.userId)));
            GetCollection<Quiz>().Indexes.CreateOne(new CreateIndexModel<Quiz>(Builders<Quiz>.IndexKeys.Ascending(quiz => quiz.userId)));
            GetCollection<Resume>().Indexes.CreateOne(new CreateIndexModel<Resume>(Builders<Resume>.IndexKeys.Ascending(resume => resume.UserId)));

            var refreshTokens = GetCollection<RefreshToken>().Indexes;
            refreshTokens.CreateOne(new CreateIndexModel<RefreshToken>(Builders<RefreshToken>.IndexKeys.Ascending(token => token.TokenHash), new CreateIndexOptions { Unique = true }));
            // TTL: MongoDB deletes expired tokens.
            refreshTokens.CreateOne(new CreateIndexModel<RefreshToken>(Builders<RefreshToken>.IndexKeys.Ascending(token => token.ExpiresAt), new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }));
        }

        private IMongoCollection<T> GetCollection<T>()
        {
            var collectionName = typeof(T).GetCustomAttributes<CollectionNameAttribute>()
              .FirstOrDefault()?.Name;
            if (collectionName == null)
            {
                throw new ArgumentException("Data model must have a CollectionName attribute");
            }
            return _database.GetCollection<T>(collectionName);
        }
    }

}
