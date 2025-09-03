using ChatBotBahiaAPI.Services.Interfaces;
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
            // Si hay error de cuota o cualquier otro, simulamos embeddings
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
        var chunks = SplitText(text, chunkSize);

        // Ejecuta todos los embeddings en paralelo
        var tasks = chunks.Select(chunk => GenerateEmbeddingAsync(chunk));
        var embeddings = await Task.WhenAll(tasks);

        return embeddings.ToList();
    }

    /// <summary>
    /// Divide el texto en chunks de tamaño especificado
    /// </summary>
    private IEnumerable<string> SplitText(string text, int chunkSize)
    {
        for (int i = 0; i < text.Length; i += chunkSize)
            yield return text.Substring(i, Math.Min(chunkSize, text.Length - i));
    }
}
