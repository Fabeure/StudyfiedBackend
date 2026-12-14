using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Mongo2Go;
using MongoDB.Driver;
using MongoDbGenericRepository;
using StudyfiedBackend.DataLayer;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace StudyfiedBackendUnitTests.Mock.DataLayer
{
    public class FakeServiceWithInMemoryDataLayer : IDisposable
    {
        private readonly WebApplicationFactory<Program> _appFactory;
        public MongoDbRunner Runner { get; }
        public MongoClient Client { get; }
        public IMongoDatabase Database { get; }

        public HttpClient FakeHttpClient { get; }
        public string JwtKey { get; }

        public FakeServiceWithInMemoryDataLayer()
        {
            Runner = MongoDbRunner.Start();
            Client = new MongoClient(Runner.ConnectionString);
            Database = Client.GetDatabase("InMemoryDb");

            // create fake mongo context:
            IMongoContext fakeContext = new MongoContext(client: Client, database: Database);

            // Create WebApplicationFactory for in-memory testing
            _appFactory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureTestServices(services =>
                    {
                        // Replace existing MongoDB context
                        services.RemoveAll<IMongoContext>();
                        services.AddSingleton<IMongoContext>((_) => fakeContext);
                        // Identity's user store reads IMongoDbContext; keep it off the .env database.
                        services.RemoveAll<IMongoDbContext>();
                        services.AddSingleton<IMongoDbContext>(new MongoDbContext(Database));
                    });
                });
            JwtKey = _appFactory.Services.GetRequiredService<IConfiguration>()["jwt_key"]!;
            FakeHttpClient = CreateClient(JwtKey);
        }

        // Signs a token with the given key, so requests go through the real JWT validation.
        public HttpClient CreateClient(string? signingKey, string userId = "test-user")
        {
            var client = _appFactory.CreateClient();
            if (signingKey != null)
            {
                var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(claims: new[] { new Claim(ClaimTypes.NameIdentifier, userId) }, expires: DateTime.UtcNow.AddHours(1), signingCredentials: credentials);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
            }
            return client;
        }

        public void ResetDatabase() => Client.DropDatabase("InMemoryDb");

        // xUnit calls this once, after the last test in the collection.
        public void Dispose()
        {
            _appFactory.Dispose();
            Runner.Dispose();
        }
    }

    [CollectionDefinition("Database collection")]
    public class DatabaseCollectionWithWebAppFactory : ICollectionFixture<FakeServiceWithInMemoryDataLayer>
    {
        // This class has no code, and is never created. Its purpose is simply
        // to be the place to apply [CollectionDefinition] and all the
        // ICollectionFixture<> interfaces.
    }
}
