using Azure;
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
builder.Configuration["Authentication:SecretForKey"] = Environment.GetEnvironmentVariable("SECRET_FOR_KEY");
builder.Configuration["Twilio:AuthToken"] = Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN");
builder.Configuration["Twilio:AccountSid"] = Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID");

// Bind Connection String
builder.Configuration["ConnectionStrings:ChatBotAcaciaConnectionString"] =
    Environment.GetEnvironmentVariable("CHATBOT_CONNECTION_STRING");

// Add services to the container.
builder.Services.AddControllers();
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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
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

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(builder.Configuration["Authentication:SecretForKey"]))
        };
    });

// Configure OpenAI Client for Azure OpenAI
var azureEndpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
var azureApiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY");
var embeddingDeployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_EMBEDDING_DEPLOYMENT");
var gptDeployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_GPT_DEPLOYMENT");

if (string.IsNullOrEmpty(azureEndpoint))
    throw new Exception("No se encontró la variable de entorno AZURE_OPENAI_ENDPOINT");

var openAIOptions = new OpenAIClientOptions()
{
    Endpoint = new Uri(azureEndpoint)
};
var credential = new AzureKeyCredential(azureApiKey);

builder.Services.AddSingleton<EmbeddingClient>(sp =>
{
    return new EmbeddingClient(
        model: embeddingDeployment,
        credential: credential,
        options: openAIOptions
    );
});
builder.Services.AddSingleton<ChatClient>(sp =>
{
    return new ChatClient(
        model: gptDeployment,
        credential: credential,
        options: openAIOptions
    );
});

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
