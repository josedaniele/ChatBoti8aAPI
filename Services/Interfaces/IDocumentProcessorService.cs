namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IDocumentProcessorService
    {
        Dictionary<string, string> GetDocumentSections(Stream fileStream, string extension);
        Dictionary<string, List<string>> GetExcelSections(Stream fileStream);
    }
}
