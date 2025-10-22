using Google.Apis.Drive.v3;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IGoogleDriveService
    {
        string GetAuthorizationUrl(Guid enterpriseId);
        Task ExchangeCodeAsync(string code, Guid enterpriseId);
        Task<DriveService> GetDriveServiceAsync(Guid enterpriseId);

        //Task<Stream> DownloadFileAsync(Guid enterpriseId, string fileId);

    }
}
