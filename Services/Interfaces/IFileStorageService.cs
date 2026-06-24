using ChatBoti8aAPI.Data.Models.File;
using ChatBoti8aAPI.Services.Models;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task DeleteFileAsync(Guid enterpriseId, string fileName);
        Task<List<FileUploadResult>> ProcessFilesAsync(FileUploadDto files, Guid enterpriseId, List<GoogleDriveUploadedFile>? driveFiles = null, bool isSync = false);
    }
}
