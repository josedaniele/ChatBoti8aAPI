namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IDocumentProcessorService
    {
        Dictionary<string, string> GetDocumentSections(Stream fileStream, string extension);
        Dictionary<string, string> GetExcelSections(Stream fileStream);
    }
}
