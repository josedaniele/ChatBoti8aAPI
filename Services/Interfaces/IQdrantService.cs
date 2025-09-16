using Qdrant.Client.Grpc;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IQdrantService
    {
        Task CreateCollectionAsync(string collectionName, int vectorSize);
        Task InsertEmbeddingAsync(string collectionName, string id, float[] vector, Dictionary<string, object> metadata);
        Task<IReadOnlyList<ScoredPoint>> SearchAsync(string collectionName, float[] queryVector, int topK = 5);
        Task DeleteByFileNameAsync(string collectionName, string filenameToDelete)
    }
}
