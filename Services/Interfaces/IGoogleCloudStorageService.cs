namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IGoogleCloudStorageService
    {
        Task<string> UploadPdfAsync(byte[] pdfBytes, string fileName);
        string GenerateSignedUrl(string fileName, int minutesValid = 5);
        Task DeleteFileAsync(string fileName);

    }
}
