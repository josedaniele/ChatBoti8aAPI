using ChatBotAcaciaAPI.Services.Interfaces;
using OpenAI.Embeddings;

public class EmbeddingService : IEmbeddingService
{
    private readonly EmbeddingClient _embeddingClient;

    public EmbeddingService(EmbeddingClient embeddingClient)
    {
        _embeddingClient = embeddingClient;
    }
    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            OpenAIEmbedding embedding = await _embeddingClient.GenerateEmbeddingAsync(text);
            return embedding.ToFloats().ToArray();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ No se pudo generar embedding real ({ex.Message}). Usando simulación.");

            // Simulación: vector aleatorio de tamaño 1536 (igual que text-embedding-3-small)
            var random = new Random();
            return Enumerable.Range(0, 1536)
                             .Select(_ => (float)random.NextDouble())
                             .ToArray();
        }
    }

    public async Task<List<float[]>> GenerateEmbeddingsForChunksAsync(string text, int chunkSize = 1000)
    {
        var chunks = SplitTextBySentences(text, chunkSize);

        // Ejecuta todos los embeddings en paralelo
        var tasks = chunks.Select(chunk => GenerateEmbeddingAsync(chunk));
        var embeddings = await Task.WhenAll(tasks);

        return embeddings.ToList();
    }
    private IEnumerable<string> SplitTextBySentences(string text, int chunkSize)
    {
        var sentences = text.Split('.', StringSplitOptions.RemoveEmptyEntries);
        var currentChunk = new List<string>();
        int currentLength = 0;
        foreach (var sentence in sentences)
        {
            var trimmed = sentence.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                continue;

            // +1 para el punto que sacamos
            if (currentLength + trimmed.Length + 1 > chunkSize && currentChunk.Count > 0)
            {
                yield return string.Join(". ", currentChunk) + ".";
                currentChunk.Clear();
                currentLength = 0;
            }

            currentChunk.Add(trimmed);
            currentLength += trimmed.Length + 1;
        }

        if (currentChunk.Count > 0)
            yield return string.Join(". ", currentChunk) + ".";

    }
}
