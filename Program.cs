using Azure;
using ChatBoti8aAPI.BackgroundServices;
using ChatBoti8aAPI.Configuration;
using ChatBoti8aAPI.Data.Profiles;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Implementations;
using ChatBoti8aAPI.Services.Interfaces;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
string? GetSecret(string envVar, string secretFile)
{
    string? value = Environment.GetEnvironmentVariable(envVar);
    if (!string.IsNullOrEmpty(value)) return value;
    if (File.Exists(secretFile)) return File.ReadAllText(secretFile).Trim();
    return null;
}
// Authentication
builder.Configuration["Authentication:SecretForKey"] =
    GetSecret("SECRET_FOR_KEY", "/run/secrets/secret_for_key")
    ?? builder.Configuration["Authentication:SecretForKey"];

// Twilio
builder.Configuration["Twilio:AuthToken"] =
    GetSecret("TWILIO_AUTH_TOKEN", "/run/secrets/twilio_auth_token")
    ?? builder.Configuration["Twilio:AuthToken"];

builder.Configuration["Twilio:AccountSid"] =
    GetSecret("TWILIO_ACCOUNT_SID", "/run/secrets/twilio_account_sid")
    ?? builder.Configuration["Twilio:AccountSid"];
builder.Configuration["Twilio:FromNumber"] =
    GetSecret("TWILIO_FROM_NUMBER", "/run/secrets/twilio_from_number")
    ?? builder.Configuration["Twilio:FromNumber"];

// MySQL
builder.Configuration["ConnectionStrings:ChatBoti8aConnectionString"] =
    GetSecret("CHATBOT_CONNECTION_STRING", "/run/secrets/chatbot_connection_string")
    ?? builder.Configuration.GetConnectionString("ChatBoti8aConnectionString");

// OpenAI
builder.Configuration["OpenAI:Endpoint"] =
    GetSecret("OPENAI_ENDPOINT", "/run/secrets/openai_endpoint")
    ?? builder.Configuration["OpenAI:Endpoint"];

builder.Configuration["OpenAI:ApiKey"] =
    GetSecret("OPENAI_KEY", "/run/secrets/openai_key")
    ?? builder.Configuration["OpenAI:ApiKey"];

builder.Configuration["OpenAI:EmbeddingDeployment"] =
    GetSecret("OPENAI_EMBEDDING_DEPLOYMENT", "/run/secrets/openai_embedding_deployment")
    ?? builder.Configuration["OpenAI:EmbeddingDeployment"];

builder.Configuration["OpenAI:GptDeployment"] =
    GetSecret("OPENAI_GPT_DEPLOYMENT", "/run/secrets/openai_gpt_deployment")
    ?? builder.Configuration["OpenAI:GptDeployment"];

// Qdrant
builder.Configuration["Qdrant:ApiKey"] =
    GetSecret("QDRANT_API_KEY", "/run/secrets/qdrant_api_key")
    ?? builder.Configuration["Qdrant:ApiKey"];

builder.Configuration["Qdrant:Url"] =
    GetSecret("QDRANT_URL", "/run/secrets/qdrant_url")
    ?? builder.Configuration["Qdrant:Url"];
//Google Drive
builder.Configuration["Google:ClientId"] =
    GetSecret("GOOGLE_CLIENT_ID", "/run/secrets/google_client_id")
    ?? builder.Configuration["Google:ClientId"];

builder.Configuration["Google:ClientSecret"] =
    GetSecret("GOOGLE_CLIENT_SECRET", "/run/secrets/google_client_secret")
    ?? builder.Configuration["Google:ClientSecret"];

builder.Configuration["Google:RedirectUri"] =
    GetSecret("GOOGLE_REDIRECT_URI", "/run/secrets/google_redirect_uri")
    ?? builder.Configuration["Google:RedirectUri"];
//Google Cloud Storage
builder.Configuration["GoogleCloud:CredentialsPath"] =
    GetSecret("GOOGLE_CLOUD_CREDENTIALS", "/run/secrets/google_cloud_credentials")
    ?? builder.Configuration["GoogleCloud:CredentialsPath"];


// Add services to the container.
builder.Services.Configure<AuthenticationSettings>(builder.Configuration.GetSection("Authentication"));
builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("Twilio"));
builder.Services.Configure<OpenAISettings>(builder.Configuration.GetSection("OpenAI"));
builder.Services.Configure<QdrantSettings>(builder.Configuration.GetSection("Qdrant"));
builder.Services.Configure<GoogleSettings>(builder.Configuration.GetSection("Google"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("CustomCorsPolicy", policy =>
    {
            policy.WithOrigins("https://admin.i8a.com.ar")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
    });
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(setupAction =>
{
    setupAction.AddSecurityDefinition("ChatBoti8aAPIBearerAuth", new OpenApiSecurityScheme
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
                    Id = "ChatBoti8aAPIBearerAuth"                }
            },
            new List<string>()
        }
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("LoginLimit", httpContext =>
    {
        string ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetTokenBucketLimiter(ip, _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = 10,
            TokensPerPeriod = 10,
            ReplenishmentPeriod = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });

    options.RejectionStatusCode = 429; // Too Many Requests
});

// DB context
string? connectionString = builder.Configuration.GetConnectionString("ChatBoti8aConnectionString");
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
AuthenticationSettings? authSettings = builder.Configuration.GetSection("Authentication").Get<AuthenticationSettings>();
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = authSettings.Issuer,
            ValidAudience = authSettings.Audience,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(authSettings.SecretForKey)
                ),
            ClockSkew = TimeSpan.Zero
        };
    });

// Configure OpenAI Client for OpenAI
OpenAISettings? openAISettings = builder.Configuration.GetSection("OpenAI").Get<OpenAISettings>();

OpenAIClientOptions? openAIOptions = new OpenAIClientOptions { Endpoint = new Uri(openAISettings.Endpoint) };
AzureKeyCredential? credential = new AzureKeyCredential(openAISettings.ApiKey);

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
builder.Services.AddSingleton<IPasswordService, PasswordService>();
builder.Services.AddSingleton<IGoogleCloudStorageService, GoogleCloudStorageService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ISuperAdminService, SuperAdminService>();
builder.Services.AddScoped<IWspUserService, WspUserService>();
builder.Services.AddScoped<IEnterpriseService, EnterpriseService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IFileRecordService, FileRecordService>();
builder.Services.AddScoped<IGoogleDriveService, GoogleDriveService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPropertyService, PropertyService>();
builder.Services.AddScoped<IWhatsAppService, WhatsAppService>();
builder.Services.AddHttpClient<ITgiApiService, TgiApiService>();
builder.Services.AddHostedService<GoogleDriveSyncService>();
builder.Services.AddHostedService<TgiMonthlyService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedOptions.KnownNetworks.Clear();
forwardedOptions.KnownProxies.Clear();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders(forwardedOptions);
app.UseHttpsRedirection();
app.UseCors("CustomCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();
