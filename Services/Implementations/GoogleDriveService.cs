using ChatBoti8aAPI.Configuration;
using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using ChatBoti8aAPI.Services.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class GoogleDriveService : IGoogleDriveService
{
    private readonly GoogleSettings _googleSettings;
    private readonly IFileStorageService _fileStorageService;
    private readonly SystemContext _context;

    public GoogleDriveService(IOptions<GoogleSettings> googleSettings,IFileStorageService fileStorageService, SystemContext context)
    {
        _googleSettings = googleSettings.Value;
        _fileStorageService = fileStorageService;
        _context = context;
    }

    private GoogleAuthorizationCodeFlow CreateFlow() => new GoogleAuthorizationCodeFlow(
        new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets
            {
                ClientId = _googleSettings.ClientId,
                ClientSecret = _googleSettings.ClientSecret
            },
            Scopes = new[] { DriveService.Scope.DriveReadonly }
        });

    public string GetAuthorizationUrl(Guid enterpriseId)
    {
        var flow = CreateFlow();
        string? redirectUri = _googleSettings.RedirectUri;

        AuthorizationCodeRequestUrl request = flow.CreateAuthorizationCodeRequest(redirectUri);
        request.State = enterpriseId.ToString();

        return request.Build().AbsoluteUri;
    }

    public async Task ExchangeCodeAsync(string code, Guid enterpriseId)
    {
        var flow = CreateFlow();
        string? redirectUri = _googleSettings.RedirectUri;

        TokenResponse token = await flow.ExchangeCodeForTokenAsync(
            userId: enterpriseId.ToString(),
            code: code,
            redirectUri: redirectUri,
            taskCancellationToken: CancellationToken.None
        );

        GoogleUserToken? existing = await _context.Set<GoogleUserToken>()
            .FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);

        if (existing is null)
        {
            GoogleUserToken newToken = new GoogleUserToken
            {
                EnterpriseID = enterpriseId,
                AccessToken = token.AccessToken,
                RefreshToken = token.RefreshToken,
                AccessTokenExpiresAt = token.IssuedUtc.AddSeconds(token.ExpiresInSeconds ?? 3600)
            };
            _context.Add(newToken);
        }
        else
        {
            existing.AccessToken = token.AccessToken;
            existing.RefreshToken = token.RefreshToken;
            existing.AccessTokenExpiresAt = token.IssuedUtc.AddSeconds(token.ExpiresInSeconds ?? 3600);
            _context.Update(existing);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DisconnectAsync(Guid enterpriseId)
    {
        GoogleUserToken? token = await _context.GoogleUserTokens
            .FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);

        if (token != null)
        {
            try
            {
                var flow = CreateFlow();
                await flow.RevokeTokenAsync(enterpriseId.ToString(), token.RefreshToken, CancellationToken.None);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error revocando token de Google: {ex.Message}");
            }
            _context.GoogleUserTokens.Remove(token);
        }

        GoogleDriveFolder? folder = await _context.GoogleDriveFolders
            .FirstOrDefaultAsync(f => f.EnterpriseID == enterpriseId);

        if (folder != null)
            _context.GoogleDriveFolders.Remove(folder);

        await _context.SaveChangesAsync();
    }

    public async Task<DriveService> GetDriveServiceAsync(Guid enterpriseId)
    {
        GoogleUserToken? token = await _context.Set<GoogleUserToken>()
            .FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);

        if (token == null)
            return null;

        var flow = CreateFlow();
        UserCredential credential = new UserCredential(flow, enterpriseId.ToString(), new Google.Apis.Auth.OAuth2.Responses.TokenResponse
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            ExpiresInSeconds = (long)(token.AccessTokenExpiresAt - DateTime.UtcNow).TotalSeconds
        });

        // refresh token if expired
        try
        {

            if (DateTime.UtcNow >= token.AccessTokenExpiresAt)
            {
                bool refreshed = await credential.RefreshTokenAsync(CancellationToken.None);

                if (!refreshed)
                    throw new Exception("invalid_grant");

                token.AccessToken = credential.Token.AccessToken;
                token.AccessTokenExpiresAt = credential.Token.IssuedUtc.AddSeconds(credential.Token.ExpiresInSeconds ?? 3600);
                await _context.SaveChangesAsync();
            }

            DriveService driveService = new DriveService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "ChatBoti8aAPI"
            });

            var aboutRequest = driveService.About.Get();
            aboutRequest.Fields = "user, storageQuota";
            var about = await aboutRequest.ExecuteAsync();

            return driveService;
        }
        catch (Google.GoogleApiException ex)
        {
            if (ex.Error?.Message?.Contains("invalid_grant") == true || ex.Error?.Code == 401)
            {
                await DeleteInvalidTokenAsync(token);
            }
            throw;
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("invalid_grant"))
            {
                await DeleteInvalidTokenAsync(token);
            }
            throw;
        }
    }

    public async Task<bool> IsAuthenticatedAsync(Guid enterpriseId)
    {
        GoogleUserToken? token = await _context.GoogleUserTokens
            .FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);

        if (token == null)
            return false;

        try
        {
            var drive = await GetDriveServiceAsync(enterpriseId);

            if (drive == null)
                return false;

            return true;
        }
        catch
        {
            return false;
        }
    }
    public async Task<GoogleUserToken?> GetTokenIfValidAsync(Guid enterpriseId)
    {
        GoogleUserToken? token = await _context.GoogleUserTokens.FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);
        if (token == null) return null;

        if (DateTime.UtcNow >= token.AccessTokenExpiresAt)
        {
            DriveService driveService = await GetDriveServiceAsync(enterpriseId);
            token = await _context.GoogleUserTokens.FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);
        }

        return token;
    }

    public async Task SetSelectedFolderAsync(Guid enterpriseId, string folderId, string folderName)
    {
        GoogleDriveFolder? folder = await _context.GoogleDriveFolders
            .FirstOrDefaultAsync(f => f.EnterpriseID == enterpriseId);

        if (folder == null)
        {
            folder = new GoogleDriveFolder
            {
                EnterpriseID = enterpriseId,
                FolderId = folderId,
                FolderName = folderName
            };
            _context.Add(folder);
        }
        else
        {
            folder.FolderId = folderId;
            folder.FolderName = folderName;
            _context.Update(folder);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<GoogleDriveFolder?> GetSelectedFolderAsync(Guid enterpriseId)
    {
        return await _context.GoogleDriveFolders
            .FirstOrDefaultAsync(f => f.EnterpriseID == enterpriseId);
    }

    public async Task<List<GoogleDriveFile>> GetFilesFromSelectedFolderAsync(Guid enterpriseId)
    {
        DriveService driveService = await GetDriveServiceAsync(enterpriseId);
        GoogleDriveFolder? folder = await _context.GoogleDriveFolders.FirstOrDefaultAsync(f => f.EnterpriseID == enterpriseId);
        if (folder == null) throw new Exception("No se seleccionó carpeta de Google Drive");

        var request = driveService.Files.List();
        request.Q = $"'{folder.FolderId}' in parents and trashed = false";
        request.Fields = "files(id, name, mimeType, modifiedTime, md5Checksum)";

        FileList result = await request.ExecuteAsync();

        return result.Files
            .Select(f => new GoogleDriveFile
            {
                Id = f.Id,
                Name = f.Name,
                MimeType = f.MimeType,
                ModifiedTime = f.ModifiedTimeDateTimeOffset?.UtcDateTime.ToUniversalTime(),
                Md5Checksum = f.Md5Checksum
            })
            .ToList();
    }

    public async Task SyncDriveFilesAsync(Guid enterpriseId)
    {
        string[] validExtensions = { ".pdf", ".xlsx", ".png", ".jpg", ".jpeg", ".tif", ".tiff", ".bmp" };
        string[] validGoogleMimeTypes =
        {
        "application/vnd.google-apps.spreadsheet",
        "application/vnd.google-apps.document"
    };

        List<GoogleDriveFile> files = await GetFilesFromSelectedFolderAsync(enterpriseId);
        DriveService driveService = await GetDriveServiceAsync(enterpriseId);

        List<GoogleDriveUploadedFile> driveFiles = new();

        foreach (var file in files)
        {
            string extension = Path.GetExtension(file.Name).ToLower();

            string finalName = file.Name;

            bool isGoogleSheet = file.MimeType == "application/vnd.google-apps.spreadsheet";

            bool isGoogleDoc = file.MimeType == "application/vnd.google-apps.document";

            if (isGoogleSheet)
            {
                if (!finalName.EndsWith(".xlsx"))
                    finalName += ".xlsx";
            }
            else if (isGoogleDoc)
            {
                finalName = Path.ChangeExtension(finalName, ".pdf");
            }

            if (!validExtensions.Contains(Path.GetExtension(finalName).ToLower()) &&
                !validGoogleMimeTypes.Contains(file.MimeType))
            {
                continue;
            }

            FileRecord? existingRecord =
                await _context.FileRecords.FirstOrDefaultAsync(r =>
                    r.FileName == finalName &&
                    r.EnterpriseId == enterpriseId);

            if (existingRecord != null)
            {
                bool sameMd5 = existingRecord.Md5Checksum != null &&
                               existingRecord.Md5Checksum == file.Md5Checksum;

                bool notModified = file.ModifiedTime <= existingRecord.UploadedAt.ToUniversalTime();

                if (sameMd5 || notModified)
                    continue;
            }

            MemoryStream stream = new MemoryStream();

            if (isGoogleSheet)
            {
                var export = driveService.Files.Export(
                    file.Id,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                await export.DownloadAsync(stream);
            }
            else if (isGoogleDoc)
            {
                var export = driveService.Files.Export(file.Id, "application/pdf");
                await export.DownloadAsync(stream);
            }
            else
            {
                await driveService.Files.Get(file.Id).DownloadAsync(stream);
            }

            stream.Position = 0;

            driveFiles.Add(new GoogleDriveUploadedFile
            {
                File = new FormFile(stream, 0, stream.Length, finalName, finalName),
                Md5Checksum = file.Md5Checksum,
                ModifiedTime = file.ModifiedTime
            });
        }

        if (driveFiles.Any())
        {
            await _fileStorageService.ProcessFilesAsync(
                new FileUploadDto(),
                enterpriseId,
                driveFiles,
                isSync: true
            );
        }
    }

    private async Task DeleteInvalidTokenAsync(GoogleUserToken token)
    {
        Guid enterpriseId = token.EnterpriseID;
        _context.Remove(token);
        GoogleDriveFolder? folder = await _context.Set<GoogleDriveFolder>()
        .FirstOrDefaultAsync(f => f.EnterpriseID == enterpriseId);

        if (folder != null)
        {
            _context.Remove(folder);
        }

        await _context.SaveChangesAsync();

    }
}
