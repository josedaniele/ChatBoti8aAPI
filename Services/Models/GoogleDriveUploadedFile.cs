namespace ChatBoti8aAPI.Services.Models
{
    public class GoogleDriveUploadedFile
    {
        public IFormFile File { get; set; } = null!;
        public string? Md5Checksum { get; set; }
        public DateTime? ModifiedTime { get; set; }
    }
}
