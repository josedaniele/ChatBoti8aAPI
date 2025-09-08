using ChatBotAcaciaAPI.Services.Implemantions;
using ChatBotAcaciaAPI.Services.Interfaces;

public class QueryService : IQueryService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IQdrantService _qdrantService;
    private readonly IAIService _aiService;

    public QueryService(
        IEmbeddingService embeddingService,
        IQdrantService qdrantService,
        IAIService aiService)
    {
        _embeddingService = embeddingService;
        _qdrantService = qdrantService;
        _aiService = aiService;
    }

    public async Task<string> AnswerUserQueryAsync(string question)
    {
        var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

        var similarPoints = await _qdrantService.SearchAsync(questionEmbedding, topK: 5);

        // 3. Recuperar el contenido relevante de los PDFs (asumiendo que está en el payload)
        var context = string.Join("\n", similarPoints
            .Select(p =>
                p.Payload.TryGetValue("textSnippet", out var value) && value.StringValue is not null
                    ? value.StringValue
                    : string.Empty
            ));

        var prompt = $"Contexto:\n{context}\n\n En base al contexto responde la siguiente pregunta: {question}";
        var response = await _aiService.GetResponseAsync(prompt);

        return response;
    }
}
