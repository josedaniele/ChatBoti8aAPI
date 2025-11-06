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

        Dictionary<string, string>? userFilter = null;
        if (!user.HasGlobalAccess)
        {
            userFilter = new Dictionary<string, string>
            {
                { "phoneNumber", user.PhoneNumber }
            };
        }
        var userResults = await _qdrantService.SearchAsync(
        collectionName,
        questionEmbedding,
        topK: 10,
        filters: userFilter
        );

        var generalResults = await _qdrantService.SearchAsync(
        collectionName,
        questionEmbedding,
        topK: 10
        );
        var allResults = userResults.Concat(generalResults).ToList();

        var generalContext = new List<string>();
        var userContext = new List<string>();

        foreach (var p in allResults)
        {
            var snippet = p.Payload.TryGetValue("textSnippet", out var s) ? s.StringValue : string.Empty;
            var sectionTitle = p.Payload.TryGetValue("section", out var t) ? t.StringValue : "General";
            var fileName = p.Payload.TryGetValue("fileName", out var f) ? f.StringValue : string.Empty;
            var hasPhoneInPayload = p.Payload.TryGetValue("phoneNumber", out var phoneValue);
            
            var phoneInPayload = hasPhoneInPayload ? phoneValue.StringValue : null;
            string? phoneInFile = null;

            if (!string.IsNullOrEmpty(fileName))
            {
                var underscoreIndex = fileName.IndexOf('_');
                if (underscoreIndex > 0)
                {
                    var prefix = fileName.Substring(0, underscoreIndex);
                    if (prefix.All(char.IsDigit))
                        phoneInFile = prefix;
                }
            }

            if (user.HasGlobalAccess)
            {
                userContext.Add($"Sección: {sectionTitle}\n{snippet}");
            }
            else if (phoneInPayload == user.PhoneNumber || phoneInFile == user.PhoneNumber)
            {
                userContext.Add($"Sección: {sectionTitle}\n{snippet}");
            }
            else if (string.IsNullOrEmpty(phoneInPayload) && string.IsNullOrEmpty(phoneInFile))
            {
                generalContext.Add($"Sección: {sectionTitle}\n{snippet}");
            }
        }

        var userPrompt = $"Información general:\n{string.Join("\n\n", generalContext)}\n\n" +
                     $"Información específica para el usuario {user.PhoneNumber}:\n{string.Join("\n\n", userContext)}\n\n" +
                     $"Pregunta del usuario:\n{question}";
        var systemInstrucions = "Eres un asistente para empresas polirubro(RRHH, Corredor inmobiliario, CEO, etc." +
        "Las fechas deben ser respondidas en dd/mm/yyyy. " +
        "Se amable y directo con el usuario y no des mas informacion mas alla de la que se te proporciona.";
        var response = await _aiService.GetResponseAsync(user.PhoneNumber , userPrompt, systemInstrucions);

        return response;
    }
}
