using Azure;
using ChatBotAcaciaAPI.Configuration;
using ChatBotAcaciaAPI.Data.Profiles;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Implementations;
using ChatBotAcaciaAPI.Services.Interfaces;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Bind Authentication
builder.Services.Configure<AuthenticationSettings>(builder.Configuration.GetSection("Authentication"));
builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("Twilio"));
builder.Services.Configure<OpenAISettings>(builder.Configuration.GetSection("OpenAI"));
builder.Services.Configure<QdrantSettings>(builder.Configuration.GetSection("Qdrant"));

// Overwrite from environment variables
builder.Configuration["Authentication:SecretForKey"] =
    Environment.GetEnvironmentVariable("SECRET_FOR_KEY") ?? builder.Configuration["Authentication:SecretForKey"];

builder.Configuration["Twilio:AuthToken"] =
    Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN") ?? builder.Configuration["Twilio:AuthToken"];
builder.Configuration["Twilio:AccountSid"] =
    Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID") ?? builder.Configuration["Twilio:AccountSid"];

builder.Configuration["ConnectionStrings:ChatBotAcaciaConnectionString"] =
    Environment.GetEnvironmentVariable("CHATBOT_CONNECTION_STRING") ?? builder.Configuration.GetConnectionString("ChatBotAcaciaConnectionString");

builder.Configuration["OpenAI:Endpoint"] =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? builder.Configuration["OpenAI:Endpoint"];
builder.Configuration["OpenAI:ApiKey"] =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY") ?? builder.Configuration["OpenAI:ApiKey"];
builder.Configuration["OpenAI:EmbeddingDeployment"] =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_EMBEDDING_DEPLOYMENT") ?? builder.Configuration["OpenAI:EmbeddingDeployment"];
builder.Configuration["OpenAI:GptDeployment"] =
    Environment.GetEnvironmentVariable("AZURE_OPENAI_GPT_DEPLOYMENT") ?? builder.Configuration["OpenAI:GptDeployment"];

builder.Configuration["Qdrant:ApiKey"] =
    Environment.GetEnvironmentVariable("QDRANT_API_KEY") ?? builder.Configuration["Qdrant:ApiKey"];
builder.Configuration["Qdrant:Url"] =
    Environment.GetEnvironmentVariable("QDRANT_URL") ?? builder.Configuration["Qdrant:Url"];

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(setupAction =>
{
    setupAction.AddSecurityDefinition("ChatBotAcaciaAPIBearerAuth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        Description = "Paste Token Generated upon login."
    });

    setupAction.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ChatBotAcaciaAPIBearerAuth"                }
            },
            new List<string>()
        }
    });
});
// DB context
var connectionString = builder.Configuration.GetConnectionString("ChatBotAcaciaConnectionString");
builder.Services.AddDbContextPool<SystemContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(3));

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});
// JWT Authentication
var authSettings = builder.Configuration.GetSection("Authentication").Get<AuthenticationSettings>();
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = authSettings.Issuer,
            ValidAudience = authSettings.Audience,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(authSettings.SecretForKey))
        };
    });

// Configure OpenAI Client for Azure OpenAI
var openAISettings = builder.Configuration.GetSection("OpenAI").Get<OpenAISettings>();

var openAIOptions = new OpenAIClientOptions { Endpoint = new Uri(openAISettings.Endpoint) };
var credential = new AzureKeyCredential(openAISettings.ApiKey);

builder.Services.AddSingleton<EmbeddingClient>(_ =>
    new EmbeddingClient(model: openAISettings.EmbeddingDeployment, credential: credential, options: openAIOptions));

builder.Services.AddSingleton<ChatClient>(_ =>
    new ChatClient(model: openAISettings.GptDeployment, credential: credential, options: openAIOptions));

AdminMappingConfig.RegisterMappings();
builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
builder.Services.AddScoped<IMapper, ServiceMapper>();

builder.Services.AddSingleton<IDocumentProcessorService, DocumentProcessorService>();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<IQdrantService, QdrantService>();
builder.Services.AddSingleton<IAIService, AIService>();
builder.Services.AddSingleton<IQueryService, QueryService>();
builder.Services.AddSingleton<IFileStorageService, FileStorageService>();
builder.Services.AddSingleton<IPasswordService, PasswordService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ISuperAdminService, SuperAdminService>();
builder.Services.AddScoped<IWspUserService, WspUserService>();
builder.Services.AddScoped<IEnterpriseService, EnterpriseService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
