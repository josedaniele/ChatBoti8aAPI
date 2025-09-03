using ChatBotBahiaAPI.Services.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

public class QdrantService: IQdrantService
{
    private readonly QdrantClient _client;
    private readonly string _collectionName = "embeddings";

    public QdrantService(string url = "http://localhost:6334")
    {
        _client = new QdrantClient(new Uri(url));
    }

    // Crear la colección si no existe
    public async Task CreateCollectionAsync(int vectorSize)
    {
        try
        {
            await _client.CreateCollectionAsync(_collectionName, new VectorParams
            {
                Size = (ulong)vectorSize,
                Distance = Distance.Cosine
            });
        }
        catch (Exception ex)
        {
            // Manejar excepciones, como si la colección ya existe
            Console.WriteLine($"Error al crear la colección: {ex.Message}");
        }
    }

    // Insertar embedding con metadata
    public async Task InsertEmbeddingAsync(string id, float[] vector, Dictionary<string, object> metadata)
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

        await _client.UpsertAsync(_collectionName, new[] { point });
    }

    // Buscar embeddings similares
    public async Task<IReadOnlyList<ScoredPoint>> SearchAsync(float[] queryVector, int topK = 5)
    {
        var results = await _client.SearchAsync(
            collectionName: _collectionName,
            vector: queryVector.AsMemory(),
            limit: (ulong)topK
        );

        return results;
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
