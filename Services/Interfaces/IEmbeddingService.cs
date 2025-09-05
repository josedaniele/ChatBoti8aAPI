namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(string text);
        Task<List<float[]>> GenerateEmbeddingsForChunksAsync(string text, int chunkSize = 1000);
    }
}
