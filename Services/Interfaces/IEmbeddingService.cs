namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(string text);
        Task<(List<float[]> Embeddings, List<string> Chunks)> GenerateEmbeddingsForChunksAsync(string text, int chunkSize = 500);
        Task<(List<float[]> Embeddings, List<string> Chunks)> GenerateEmbeddingsForChunksAsync(List<string> rows);

    }
}
