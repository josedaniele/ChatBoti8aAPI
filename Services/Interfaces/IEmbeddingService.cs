namespace ChatBotBahiaAPI.Services.Interfaces
{
    public interface IEmbeddingService
    {
        /// <summary>
        /// Genera embeddings para un texto completo
        /// </summary>
        Task<float[]> GenerateEmbeddingAsync(string text);

        /// <summary>
        /// Genera embeddings para un texto largo dividiéndolo en chunks
        /// </summary>
        Task<List<float[]>> GenerateEmbeddingsForChunksAsync(string text, int chunkSize = 1000);
    }
}
