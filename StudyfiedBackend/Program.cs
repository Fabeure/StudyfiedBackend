using System.Security.Claims;
using System.Text;
using AspNetCore.Identity.MongoDbCore.Extensions;
using AspNetCore.Identity.MongoDbCore.Infrastructure;
using DotnetGeminiSDK;
using DotnetGeminiSDK.Client;
using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Config;
using DotnetGeminiSDK.Requester.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using StudyfiedBackend;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.ChatBot;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Controllers.Quize;
using StudyfiedBackend.Controllers.Resumes;
using StudyfiedBackend.Controllers.Users;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.Models;

var builder = WebApplication.CreateBuilder(args);

// --- Configuration ---

var envFile = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env");
if (File.Exists(envFile))
    builder.Configuration.AddInMemoryCollection(File.ReadAllLines(envFile)
        .Select(line => line.Split('=', 2))
        .Where(kv => kv.Length == 2 && !kv[0].TrimStart().StartsWith('#'))
        .Select(kv => new KeyValuePair<string, string?>(kv[0].Trim(), kv[1].Trim().Trim('"'))));

var jwtKey = builder.Configuration[ConfigKeys.JwtKey] ?? throw new InvalidOperationException($"{ConfigKeys.JwtKey} is not configured");

// --- MongoDB ---

BsonSerializer.TryRegisterSerializer(new GuidSerializer(BsonType.String));
BsonSerializer.TryRegisterSerializer(new DateTimeSerializer(BsonType.String));
BsonSerializer.TryRegisterSerializer(new DateTimeOffsetSerializer(BsonType.String));

builder.Services.AddSingleton<IMongoContext, MongoContext>();

// --- Users and passwords (ASP.NET Identity, stored in MongoDB) ---

builder.Services.ConfigureMongoDbIdentityUserOnly<ApplicationUser, Guid>(new MongoDbIdentityConfiguration
{
    MongoDbSettings = new MongoDbSettings
    {
        ConnectionString = builder.Configuration[ConfigKeys.MongoDbUri],
        DatabaseName = builder.Configuration[ConfigKeys.MongoDbDatabaseName]
    },
    IdentityOptionsAction = options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    }
})
    .AddUserManager<UserManager<ApplicationUser>>()
    .AddSignInManager<SignInManager<ApplicationUser>>();

// --- Authentication (JWT bearer tokens) ---

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuer = false,
        ValidateAudience = false
    });

// --- App services ---

builder.Services.AddScoped<IFlashCardsService, FlashCardsService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IResumesService, ResumesService>();
builder.Services.AddScoped<IChatBotService, ChatBotService>();
builder.Services.AddScoped<IUsersService, UsersService>();

builder.Services.AddGeminiClient(gemini =>
{
    const string model = "gemini-3.5-flash-lite";
    const string modelsUrl = "https://generativelanguage.googleapis.com/v1beta/models";
    gemini.ApiKey = builder.Configuration[ConfigKeys.GeminiApiKey] ?? string.Empty;
    gemini.DefaultTextModel = model;

    // The SDK's default URLs point at gemini-1.5-pro, so override all of them.
    gemini.TextBaseUrl = $"{modelsUrl}/{model}";
    gemini.ImageBaseUrl = $"{modelsUrl}/{model}";
    gemini.ModelBaseUrl = modelsUrl;
    gemini.EmbeddingBaseUrl = modelsUrl;

    gemini.DefaultEmbeddingModel = "models/embedding-001";
});
// The SDK registers GeminiClient by type, but DI cannot choose between its constructors.
builder.Services.Replace(ServiceDescriptor.Singleton<IGeminiClient>(services =>
    new GeminiClient(services.GetRequiredService<GoogleGeminiConfig>(), services.GetRequiredService<IApiRequester>())));

// --- Web API: CORS, controllers, Swagger ---

const string corsPolicy = "AllowSpecificOrigin";
string[] allowedOrigins = { "https://fabeure.github.io", "https://localhost:5173", "https://saber-azouzi.github.io", "http://localhost:4200" };
builder.Services.AddCors(options => options.AddPolicy(corsPolicy, policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

builder.Services.AddControllers(options => options.Filters.Add<ResultCodeStatusFilter>())
    // Invalid input gets the same response shape as every other error.
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
        new BadRequestObjectResult(new BaseResponse<object>(ResultCodeEnum.BadRequest, null,
            string.Join(" ", context.ModelState.Values.SelectMany(entry => entry.Errors).Select(error => error.ErrorMessage)))));

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer" });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = JwtBearerDefaults.AuthenticationScheme } }] = Array.Empty<string>()
    });
});

// --- Request pipeline (order matters) ---

var app = builder.Build();

app.Services.GetRequiredService<IMongoContext>().CreateIndexes();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(corsPolicy);
app.UseHttpsRedirection();
app.UseAuthentication(); // Who is calling: reads and verifies the JWT.

// Local Swagger testing: requests without a valid token run as a fixed user. Never on outside Development.
if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>(ConfigKeys.DevAuthBypass))
{
    const string devUserId = "local-dev-user";
    app.Logger.LogWarning("{Setting} is on: requests without a valid token run as {UserId}", ConfigKeys.DevAuthBypass, devUserId);
    app.Use((context, next) =>
    {
        if (context.User.Identity?.IsAuthenticated != true)
            context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, devUserId) }, ConfigKeys.DevAuthBypass));
        return next();
    });
}

app.UseAuthorization();  // May they call this: enforces [Authorize].
app.MapControllers();

app.Run();

// Makes Program public so the tests can use WebApplicationFactory<Program>.
public partial class Program { }
