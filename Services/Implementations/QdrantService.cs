using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Services.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

public class QdrantService: IQdrantService
{
    private readonly QdrantClient _client;

    public QdrantService(string url = "http://localhost:6334")
    {
        _client = new QdrantClient(new Uri(url));
    }

    public async Task CreateCollectionAsync(Guid enterpriseId ,int vectorSize = 3072)
    {
        string collectionName= $"enterprise_{enterpriseId}";
        try
        {
        var collections = await _client.ListCollectionsAsync();
        if (collections.Contains(collectionName))
        {
            return;
        }
        await _client.CreateCollectionAsync(collectionName, new VectorParams
        {
            Size = (ulong)vectorSize,
            Distance = Distance.Cosine
        });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating collection: {ex.Message}");
        }
    }

    public async Task InsertEmbeddingAsync(string collectionName, string id, float[] vector, Dictionary<string, object> metadata)
    {
        var point = new PointStruct
        {
            Id = new PointId { Uuid = id },
            Vectors = vector
        };

        // Convertir metadata → Value
        foreach (var kv in metadata)
        {
            point.Payload.Add(kv.Key, ToGrpcValue(kv.Value));
        }

        await _client.UpsertAsync(collectionName, new[] { point });
    }

    // Buscar embeddings similares
    public async Task<IReadOnlyList<ScoredPoint>> SearchAsync(string collectionName, float[] queryVector, int topK = 5)
    {
        var results = await _client.SearchAsync(
            collectionName: collectionName,
            vector: queryVector.AsMemory(),
            limit: (ulong)topK
        );

        return results;
    }

    public async Task DeleteByFileNameAsync(string collectionName, string filenameToDelete)
    {
        try
        {
            var filter = new Filter();
            filter.Must.Add(new Condition
            {
                Field = new FieldCondition
                {
                    Key = "filename",
                    Match = new Match
                    {
                        Text = filenameToDelete
                    }
                }
            });

            var countResult = await _client.CountAsync(
                collectionName: collectionName,
                filter: filter,
                exact: true
            );

            if (countResult == 0)
            {
                Console.WriteLine($"El archivo '{filenameToDelete}' no se encuentra en la DB");
            }
            else
            {
                await _client.DeleteAsync(
                    collectionName: collectionName,
                    filter: filter
                );

                Console.WriteLine($"Se eliminaron {countResult} vectores del archivo '{filenameToDelete}'");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting embeddings for {filenameToDelete} in {collectionName}: {ex.Message}");
        }
    }

    private static Value ToGrpcValue(object obj)
    {
        return obj switch
        {
            string s => new Value { StringValue = s },
            int i => new Value { IntegerValue = i },
            long l => new Value { IntegerValue = l },
            float f => new Value { DoubleValue = f },
            double d => new Value { DoubleValue = d },
            bool b => new Value { BoolValue = b },
            _ => new Value { StringValue = obj.ToString() ?? "" }
        };
    }
}
