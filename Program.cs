using ChatBotBahiaAPI;
using ChatBotBahiaAPI.Services.Implemantions;
using ChatBotBahiaAPI.Services.Interfaces;
using OpenAI.Chat;
using OpenAI.Embeddings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ChatClient>(serviceProvider =>
{
    var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    var model = "gpt-4o";
    return new ChatClient(model, apiKey);
});
builder.Services.AddSingleton<EmbeddingClient>(sp =>
{
    var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    return new EmbeddingClient("text-embedding-3-small", apiKey);
});
builder.Services.AddSingleton<IAIService, AIService>();
builder.Services.AddSingleton<IDocumentProcessorService, DocumentProcessorService>();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<IQdrantService, QdrantService>();

// Registrar el test también
builder.Services.AddTransient<TestDocumentExtraction>();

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

// Ejecutar el test antes de arrancar el servidor
using (var scope = app.Services.CreateScope())
{
    var tester = scope.ServiceProvider.GetRequiredService<TestDocumentExtraction>();
    await tester.RunTestAsync();
    Console.WriteLine("Flujo principal sigue funcionando...");
}

app.Run();
