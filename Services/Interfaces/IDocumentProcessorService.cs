namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IDocumentProcessorService
    {
        Dictionary<string, string> GetDocumentSections(string filePath);
    }
}
