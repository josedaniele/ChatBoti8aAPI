using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Services.Interfaces;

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

    public async Task<string> AnswerUserQueryAsync(WspUserPublicDto user, string question)
    {
        var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

        var collectionName = $"enterprise_{user.EnterpriseId}";

        var similarPoints = await _qdrantService.SearchAsync(collectionName,questionEmbedding, topK: 5);

        var generalContext = new List<string>();
        var userContext = new List<string>();
        foreach (var p in similarPoints)
        {
            var snippet = p.Payload.TryGetValue("textSnippet", out var s) ? s.StringValue : string.Empty;
            var sectionTitle = p.Payload.TryGetValue("section", out var t) ? t.StringValue : "General";

            var containsAnyWaId = snippet.Contains("WaId:");

            if (containsAnyWaId)
            {
                if(user.HasGlobalAccess)
                {
                    userContext.Add($"Sección: {sectionTitle}\n{snippet}"); 
                }
                else if (snippet.Contains(user.PhoneNumber))
                {
                    userContext.Add($"Sección: {sectionTitle}\n{snippet}");            
                }
            }
            else
            {
                generalContext.Add($"Sección: {sectionTitle}\n{snippet}");
            }
        }
        // 3. Recuperar el contenido relevante de los PDFs (asumiendo que está en el payload)

        var userPrompt = $"Información general:\n{string.Join("\n\n", generalContext)}\n\n" +
                     $"Información específica para el usuario {user.PhoneNumber}:\n{string.Join("\n\n", userContext)}\n\n" +
                     $"Pregunta del usuario:\n{question}";
        var systemInstrucions = "Eres un asistente seguro. " +
        "Siempre usa la información general y la información privada solo del usuario correspondiente. " +
        "No inventes información y no compartas datos de otros usuarios.";
        var response = await _aiService.GetResponseAsync(user.PhoneNumber , userPrompt, systemInstrucions);

        return response;
    }
}
