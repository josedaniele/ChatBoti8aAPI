using Qdrant.Client.Grpc;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IQdrantService
    {
        Task CreateCollectionAsync(Guid enterpriseId, int vectorSize);
        Task InsertEmbeddingAsync(string collectionName, string id, float[] vector, Dictionary<string, object> metadata);
        Task<IReadOnlyList<ScoredPoint>> SearchAsync(string collectionName, float[] queryVector, int topK = 5, Dictionary<string, string>? filters = null);
        Task DeleteByFileNameAsync(string collectionName, string filenameToDelete);
        Task DeleteByPhoneNumberAsync(string collectionName, string phoneNumberToDelete);
        Task DeleteCollectionAsync(Guid collectionId);    
    }
}
