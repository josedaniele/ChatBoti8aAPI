using ChatBoti8aAPI.Services.Models;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task DeleteFileAsync(Guid enterpriseId, string fileName);
        Task<List<FileUploadResult>> ProcessFilesAsync(List<IFormFile> files, Guid enterpriseId, List<GoogleDriveUploadedFile>? driveFiles = null, bool isSync = false, List<bool>? layoutModes = null);
    }
}
