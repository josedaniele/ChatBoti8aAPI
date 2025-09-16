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

    public async Task<string> AnswerUserQueryAsync(string WaId, Guid enterpriseId, string question)
    {
        var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

        var collectionName = $"enterprise_{enterpriseId}";

        var similarPoints = await _qdrantService.SearchAsync(collectionName,questionEmbedding, topK: 5);

        // 3. Recuperar el contenido relevante de los PDFs (asumiendo que está en el payload)
        var context = string.Join("\n\n", similarPoints.Select(p =>
        {
            var sectionTitle = p.Payload.TryGetValue("section", out var t) ? t.StringValue : "General";
            var snippet = p.Payload.TryGetValue("textSnippet", out var s) ? s.StringValue : string.Empty;
            return $"Sección: {sectionTitle}\n{snippet}";
        }));

        var prompt = $"Se muestran las secciones relevantes del documento:\n\n{context}\n\n" +
             $"La conversación previa con el usuario debe ser tenida en cuenta para esta respuesta.\n" +
             $"Si el usuario pide informacion o pregunta algo respondele sin inventar información. Usuario:\n{question}";

        var response = await _aiService.GetResponseAsync(WaId , prompt);

        return response;
    }
}
