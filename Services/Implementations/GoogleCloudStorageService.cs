using Google.Cloud.Storage.V1;
using Google.Apis.Auth.OAuth2;
using ChatBoti8aAPI.Services.Interfaces;


public class GoogleCloudStorageService: IGoogleCloudStorageService
{
    private readonly string? _bucketName;
    private readonly UrlSigner _urlSigner;
    private readonly StorageClient _storageClient;

    public GoogleCloudStorageService(IConfiguration config)
{
    var credentialsPath = config["GoogleCloud:CredentialsPath"];
    _bucketName = config["GoogleCloud:BucketName"];

    if (string.IsNullOrWhiteSpace(credentialsPath))
        throw new Exception("GoogleCloud:CredentialsPath no esta configurado.");

    if (string.IsNullOrWhiteSpace(_bucketName))
        throw new Exception("GoogleCloud:BucketName no esta configurado.");

    if (!File.Exists(credentialsPath))
        throw new FileNotFoundException("No se encontraron las credenciales de acceso", credentialsPath);

    using var stream = new FileStream(credentialsPath, FileMode.Open, FileAccess.Read);
    var credential = GoogleCredential.FromStream(stream);

    _storageClient = StorageClient.Create(credential);
    _urlSigner = UrlSigner.FromCredential(credential);
}


    public async Task<string> UploadPdfAsync(byte[] pdfBytes, string fileName)
    {
        using MemoryStream stream = new MemoryStream(pdfBytes);

        await _storageClient.UploadObjectAsync(
            _bucketName,
            fileName,
            "application/pdf",
            stream
        );

        return fileName;
    }

    public string GenerateSignedUrl(string fileName, int minutesValid = 5)
    {
        string url = _urlSigner.Sign(
            _bucketName,
            fileName,
            TimeSpan.FromMinutes(minutesValid),
            HttpMethod.Get
        );

        return url;
    }
    public async Task DeleteFileAsync(string fileName)
    {
        await _storageClient.DeleteObjectAsync(_bucketName, fileName);
    }

}
