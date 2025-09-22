namespace ChatBotAcaciaAPI.Configuration
{
    public class OpenAISettings
    {
        public string Endpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string EmbeddingDeployment { get; set; } = string.Empty;
        public string GptDeployment { get; set; } = string.Empty;
    }
}
