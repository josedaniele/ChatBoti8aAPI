using ChatBoti8aAPI.Services.Interfaces;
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
           Console.WriteLine($"⚠️ No se pudo generar el embedding ({ex.Message}).");
           return Array.Empty<float>();
        }
    }

    public async Task<(List<float[]> Embeddings, List<string> Chunks)> GenerateEmbeddingsForChunksAsync(string text, int chunkSize = 500 )
    {
        var chunks = SplitTextBySentences(text, chunkSize).ToList();

        // Ejecuta todos los embeddings en paralelo
        var tasks = chunks.Select(chunk => GenerateEmbeddingAsync(chunk));
        var embeddings = await Task.WhenAll(tasks);

        return (embeddings.ToList(), chunks);
    }
    public async Task<(List<float[]> Embeddings, List<string> Chunks)> GenerateEmbeddingsForChunksAsync(List<string> rows)
    {
        var tasks = rows.Select(row => GenerateEmbeddingAsync(row));
        var embeddings = await Task.WhenAll(tasks);

        return (embeddings.ToList(), rows);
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
            {
                continue;
            }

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
        {
            yield return string.Join(". ", currentChunk) + ".";
        }
    }
}
