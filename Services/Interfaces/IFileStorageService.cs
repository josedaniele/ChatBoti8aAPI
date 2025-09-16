namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task DeleteFileAsync(Guid enterpriseId, string filePath);
        Task ProcessFilesAsync(List<IFormFile> files, Guid enterpriseId);
    }
}
