using AspNetCore.Identity.MongoDbCore.Extensions;
using AspNetCore.Identity.MongoDbCore.Infrastructure;
using DotnetGeminiSDK;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Controllers.Resumes;
using StudyfiedBackend.Controllers.Quize;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.Models;
using System.Text;
using StudyfiedBackend.Controllers.Users;
using StudyfiedBackend.Controllers.ChatBot;
using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Client;
using DotnetGeminiSDK.Config;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Repo-root .env, 4 levels above bin/<Config>/<TFM>/. Absent in Docker, which uses real env vars.
var envFile = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env");
if (File.Exists(envFile))
    builder.Configuration.AddInMemoryCollection(File.ReadAllLines(envFile)
        .Select(line => line.Split('=', 2))
        .Where(kv => kv.Length == 2 && !kv[0].TrimStart().StartsWith('#'))
        .Select(kv => new KeyValuePair<string, string?>(kv[0].Trim(), kv[1].Trim().Trim('"'))));

string[] origins = { "https://fabeure.github.io", "https://localhost:5173", "https://saber-azouzi.github.io", "http://localhost:4200" };
// Add services to the container.
BsonSerializer.RegisterSerializer(new GuidSerializer(MongoDB.Bson.BsonType.String));
BsonSerializer.RegisterSerializer(new DateTimeSerializer(MongoDB.Bson.BsonType.String));
BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(MongoDB.Bson.BsonType.String));

var mongoDbIdentityConfig = new MongoDbIdentityConfiguration
{
    MongoDbSettings = new MongoDbSettings
    {
        ConnectionString = builder.Configuration["mongodb_uri"],
        DatabaseName = "Studyfied"
    },
    IdentityOptionsAction = options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireLowercase = false;

        //lockout
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        options.Lockout.MaxFailedAccessAttempts = 5;

        options.User.RequireUniqueEmail = true;

    }

};

builder.Services.ConfigureMongoDbIdentityUserOnly<ApplicationUser, Guid>(mongoDbIdentityConfig)
    .AddUserManager<UserManager<ApplicationUser>>()
    .AddSignInManager<SignInManager<ApplicationUser>>()
    .AddDefaultTokenProviders();

builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDB"));

var jwtKey = builder.Configuration["jwt_key"] ?? throw new InvalidOperationException("jwt_key is not configured");

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;


}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = true;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// Add depencies here when adding a new service

builder.Services.AddScoped<IFlashCardsService, FlashCardsService>();
builder.Services.AddScoped<IResumesService, ResumesService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IUsersService, UsersService>();
builder.Services.AddScoped<IChatBotService, ChatBotService>();
builder.Services.AddSingleton<IMongoContext, MongoContext>();


builder.Services.AddSingleton<IGeminiClient>(provider =>
{
    var apiKey = builder.Configuration["gemini_api_key"];
    var config = new GoogleGeminiConfig
    {
        ApiKey = apiKey,
        DefaultTextModel = "gemini-3.5-flash-lite",

        // CRITICAL: Override ALL base URLs to match your model
        TextBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite",
        ImageBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite",
        ModelBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models",
        EmbeddingBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models",

        DefaultEmbeddingModel = "models/embedding-001"
    };
    return new GeminiClient(config);
});

builder.Services.AddCors(options =>
    options.AddPolicy("AllowSpecificOrigin",
    builder => builder
    .AllowAnyHeader()
    .WithOrigins(origins)
    .AllowAnyMethod()
    .AllowCredentials()));

builder.Services.AddControllers(options => options.Filters.Add<ResultCodeStatusFilter>())
    // Invalid input gets the same response shape as every other error.
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
        new BadRequestObjectResult(new BaseResponse<object>(ResultCodeEnum.BadRequest, null,
            string.Join(" ", context.ModelState.Values.SelectMany(entry => entry.Errors).Select(error => error.ErrorMessage)))));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer" });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowSpecificOrigin");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// lweh ? manedrouch 
// to specifically target this class when building the fake client in unit tests
public partial class Program { }
