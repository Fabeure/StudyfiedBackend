using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver;
using StudyfiedBackend.DataLayer;
using StudyfiedBackendUnitTests.Mock.DataLayer;

namespace StudyfiedBackendUnitTests.Tests.DataLayer
{
    [Collection("Database collection")]
    public class MongoContextTests : IDisposable
    {
        private readonly FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer;

        public MongoContextTests(FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer)
        {
            this.fakeClientWithInMemoryDataLayer = fakeClientWithInMemoryDataLayer;
        }

        [Theory]
        [InlineData("FlashCards", "userId")]
        [InlineData("Quiz", "userId")]
        [InlineData("Resume", "UserId")]
        public void CreateIndexesIndexesTheOwnerTest(string collectionName, string ownerField)
        {
            var database = fakeClientWithInMemoryDataLayer.Database;
            new MongoContext(fakeClientWithInMemoryDataLayer.Client, database).CreateIndexes();

            var indexKeys = database.GetCollection<BsonDocument>(collectionName).Indexes.List().ToList()
                .Select(index => index["key"].AsBsonDocument);

            indexKeys.Should().Contain(new BsonDocument(ownerField, 1));
        }

        public void Dispose() => fakeClientWithInMemoryDataLayer.ResetDatabase();
    }
}
