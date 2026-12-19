using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Model.Response;
using FakeItEasy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Mongo2Go;
using MongoDB.Driver;
using MongoDbGenericRepository;
using StudyfiedBackend;
using StudyfiedBackend.DataLayer;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace StudyfiedBackendUnitTests.Mock.DataLayer
{
    public class FakeServiceWithInMemoryDataLayer : IDisposable
    {
        private readonly WebApplicationFactory<Program> _appFactory;
        public MongoDbRunner? Runner { get; }
        public MongoClient Client { get; }
        public IMongoDatabase Database { get; }

        public HttpClient FakeHttpClient { get; }
        public string JwtKey { get; }

        public FakeServiceWithInMemoryDataLayer()
        {
            // CI sets this: Mongo2Go's bundled mongod needs libssl1.1, which current Ubuntu runners lack.
            var mongoUri = Environment.GetEnvironmentVariable("TEST_MONGODB_URI");
            Runner = mongoUri == null ? MongoDbRunner.Start() : null;
            mongoUri ??= Runner!.ConnectionString;
            Client = new MongoClient(mongoUri);
            Database = Client.GetDatabase("InMemoryDb");

            // create fake mongo context:
            IMongoContext fakeContext = new MongoContext(client: Client, database: Database);

            // Create WebApplicationFactory for in-memory testing
            _appFactory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    // The app refuses to start without these, and CI has no .env.
                    builder.UseSetting(ConfigKeys.MongoDbUri, mongoUri);
                    builder.UseSetting(ConfigKeys.JwtKey, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
                    builder.ConfigureTestServices(services =>
                    {
                        // Replace existing MongoDB context
                        services.RemoveAll<IMongoContext>();
                        services.AddSingleton<IMongoContext>((_) => fakeContext);
                        // Identity's user store reads IMongoDbContext; keep it off the .env database.
                        services.RemoveAll<IMongoDbContext>();
                        services.AddSingleton<IMongoDbContext>(new MongoDbContext(Database));
                        services.RemoveAll<IGeminiClient>();
                        services.AddSingleton(FakeGemini());
                    });
                });
            JwtKey = _appFactory.Services.GetRequiredService<IConfiguration>()[ConfigKeys.JwtKey]!;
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

        // A client without a token, on an app started with dev_auth_bypass on.
        public HttpClient CreateClientWithDevAuthBypass(string environment) =>
            _appFactory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.UseSetting(ConfigKeys.DevAuthBypass, "true");
            }).CreateClient();

        // Replies in the formats the flashcard and quiz parsers expect, so tests need no Gemini key or network.
        private static IGeminiClient FakeGemini()
        {
            var gemini = A.Fake<IGeminiClient>();
            A.CallTo(gemini).WithReturnType<Task<GeminiMessageResponse>>()
                .ReturnsLazily(call => Task.FromResult(GeminiReply(FakeGeminiText(call.Arguments[0] as string ?? ""))));
            return gemini;
        }

        private static string FakeGeminiText(string prompt)
        {
            if (prompt.Contains("answer option and validity"))
                return "A:true#B:false#C:false#D:false";
            var flashCards = Regex.Match(prompt, @"(\d+) question answer pairs");
            if (flashCards.Success)
                return string.Concat(Enumerable.Range(1, int.Parse(flashCards.Groups[1].Value)).Select(i => $"question {i}:answer {i};"));
            var questions = Regex.Match(prompt, @"generate me (\d+) .*multichoice");
            if (questions.Success)
                return string.Join('#', Enumerable.Range(1, int.Parse(questions.Groups[1].Value)).Select(i => $"question {i}"));
            return "fake reply";
        }

        private static GeminiMessageResponse GeminiReply(string text) => new()
        {
            Candidates = new() { new Candidate { Content = new Content { Parts = new() { new Part { Text = text } } } } }
        };

        public void ResetDatabase() => Client.DropDatabase("InMemoryDb");

        // xUnit calls this once, after the last test in the collection.
        public void Dispose()
        {
            _appFactory.Dispose();
            Runner?.Dispose();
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
