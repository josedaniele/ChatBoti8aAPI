using Qdrant.Client.Grpc;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IQdrantService
    {
        Task CreateCollectionAsync(int vectorSize);
        Task InsertEmbeddingAsync(string id, float[] vector, Dictionary<string, object> metadata);
        Task<IReadOnlyList<ScoredPoint>> SearchAsync(float[] queryVector, int topK = 5);
    }
}
