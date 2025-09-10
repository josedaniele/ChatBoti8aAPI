namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file);
        Task DeleteFileAsync(string filePath);
        Task<Stream> GetFileStreamAsync(string filePath);
        Task ProcessFilesAsync(List<IFormFile> files);
    }
}
