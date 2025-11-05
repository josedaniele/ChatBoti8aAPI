using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Services.Models;
using Google.Apis.Drive.v3;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IGoogleDriveService
    {
        string GetAuthorizationUrl(Guid enterpriseId);
        Task ExchangeCodeAsync(string code, Guid enterpriseId);
        Task<DriveService> GetDriveServiceAsync(Guid enterpriseId);
        Task DisconnectAsync(Guid enterpriseId);
        Task<bool> IsAuthenticatedAsync(Guid enterpriseId);
        Task<GoogleUserToken?> GetTokenIfValidAsync(Guid enterpriseId);
        Task SetSelectedFolderAsync(Guid enterpriseId, string folderId, string folderName);
        Task<GoogleDriveFolder?> GetSelectedFolderAsync(Guid enterpriseId);
        Task<List<GoogleDriveFile>> GetFilesFromSelectedFolderAsync(Guid enterpriseId);
        Task SyncDriveFilesAsync(Guid enterpriseId);

    }
}
