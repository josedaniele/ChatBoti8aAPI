using Azure;
using ChatBotAcaciaAPI;
using ChatBotAcaciaAPI.Services.Implemantions;
using ChatBotAcaciaAPI.Services.Interfaces;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

builder.Services.AddTransient<TestDocumentExtraction>();
builder.Services.AddSingleton<IDocumentProcessorService, DocumentProcessorService>();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<IQdrantService, QdrantService>();
builder.Services.AddSingleton<IAIService, AIService>();
builder.Services.AddSingleton<IQueryService, QueryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
