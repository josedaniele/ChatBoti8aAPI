namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task DeleteFileAsync(Guid enterpriseId, string fileName);
        Task ProcessFilesAsync(List<IFormFile> files, Guid enterpriseId);
    }
}
