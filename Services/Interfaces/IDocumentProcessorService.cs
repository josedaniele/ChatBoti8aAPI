namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IDocumentProcessorService
    {
        Dictionary<string, string> GetDocumentSections(Stream fileStream, string extension, bool useLayoutMode = false);
        Dictionary<string, List<string>> GetExcelSections(Stream fileStream);
    }
}
