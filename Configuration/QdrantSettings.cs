namespace ChatBoti8aAPI.Configuration
{
    public class QdrantSettings
    {
        public string Url { get; set; } = "http://localhost:6334"; // default local
        public string? ApiKey { get; set; }
    }
}
