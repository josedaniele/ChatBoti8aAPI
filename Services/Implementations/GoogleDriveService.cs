using ChatBoti8aAPI.Configuration;
using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class GoogleDriveService : IGoogleDriveService
{
    private readonly GoogleSettings _googleSettings;
    private readonly SystemContext _context;

    public GoogleDriveService(IOptions<GoogleSettings> googleSettings, SystemContext context)
    {
        _googleSettings = googleSettings.Value;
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
    public async Task<DriveService> GetDriveServiceAsync(Guid enterpriseId)
    {
        GoogleUserToken? token = await _context.Set<GoogleUserToken>()
            .FirstOrDefaultAsync(t => t.EnterpriseID == enterpriseId);

        if (token == null)
            throw new Exception("No se encontró el token de Google para esta empresa");

        var flow = CreateFlow();
        UserCredential credential = new UserCredential(flow, enterpriseId.ToString(), new Google.Apis.Auth.OAuth2.Responses.TokenResponse
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            ExpiresInSeconds = (long)(token.AccessTokenExpiresAt - DateTime.UtcNow).TotalSeconds
        });

        // refresh token if expired
        if (DateTime.UtcNow >= token.AccessTokenExpiresAt)
        {
            await credential.RefreshTokenAsync(CancellationToken.None);
            token.AccessToken = credential.Token.AccessToken;
            token.AccessTokenExpiresAt = credential.Token.IssuedUtc.AddSeconds(credential.Token.ExpiresInSeconds ?? 3600);
            await _context.SaveChangesAsync();
        }

        return new DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "ChatBoti8aAPI"
        });
    }


}
