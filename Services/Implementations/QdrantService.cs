using ChatBoti8aAPI.Configuration;
using ChatBoti8aAPI.Services.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

public class QdrantService: IQdrantService
{
    private readonly QdrantClient _client;

    public QdrantService(IConfiguration config)
    {
        var qdrantSettings = config.GetSection("Qdrant").Get<QdrantSettings>()
                      ?? throw new Exception("No se encontró la configuración de Qdrant.");

        _client = new QdrantClient(new Uri(qdrantSettings.Url), apiKey: qdrantSettings.ApiKey);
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

        if (metadata.TryGetValue("textSnippet", out var snippetObj) && snippetObj is string snippet)
        {
            var match = System.Text.RegularExpressions.Regex.Match(snippet, @"WaId:\s*(\d+)");
            if (match.Success)
            {
                metadata["phoneNumber"] = match.Groups[1].Value;
            }
        }
        foreach (var kv in metadata)
        {
            point.Payload.Add(kv.Key, ToGrpcValue(kv.Value));
        }

        await _client.UpsertAsync(collectionName, new[] { point });
    }

    public async Task<IReadOnlyList<ScoredPoint>> SearchAsync(string collectionName, float[] queryVector, int topK = 5, Dictionary<string, string>? filters = null)
    {
        Filter? filter = null;
        if (filters != null && filters.Any())
        {
            filter = new Filter();
            foreach (var kv in filters)
            {
                filter.Must.Add(new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = kv.Key,
                        Match = new Match { Text = kv.Value }
                    }
                });
            }
        }
        var results = await _client.SearchAsync(
            collectionName: collectionName,
            vector: queryVector.AsMemory(),
            limit: (ulong)topK,
            filter: filter
        );

        return results;
    }

    public async Task DeleteByFileNameAsync(string collectionName, string filenameToDelete)
    {
        var filter = new Filter();
        filter.Must.Add(new Condition
        {
            Field = new FieldCondition
            {
                Key = "fileName",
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
            throw new KeyNotFoundException($"El archivo '{filenameToDelete}' no se encuentra en la DB");
        }
        else
        {
            await _client.DeleteAsync(
                collectionName: collectionName,
                filter: filter
            );
        }
    }
    public async Task DeleteByPhoneNumberAsync(string collectionName, string phoneNumberToDelete)
    {
        var filter = new Filter();
        filter.Must.Add(new Condition
        {
            Field = new FieldCondition
            {
                Key = "phoneNumber",
                Match = new Match
                {
                    Text = phoneNumberToDelete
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
            throw new KeyNotFoundException($"El número de teléfono '{phoneNumberToDelete}' no se encuentra en la DB");
        }
        else
        {
            await _client.DeleteAsync(
                collectionName: collectionName,
                filter: filter
            );
        }
    }
    public async Task DeleteCollectionAsync(Guid collectionId)
    {
        string collectionName= $"enterprise_{collectionId}";
        await _client.DeleteCollectionAsync(collectionName);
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
