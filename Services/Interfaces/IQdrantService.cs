using Qdrant.Client.Grpc;

namespace ChatBotBahiaAPI.Services.Interfaces
{
    public interface IQdrantService
    {
        Task CreateCollectionAsync(int vectorSize);
        Task InsertEmbeddingAsync(string id, float[] vector, Dictionary<string, object> metadata);
        Task<IReadOnlyList<ScoredPoint>> SearchAsync(float[] queryVector, int topK = 5);
    }
}
