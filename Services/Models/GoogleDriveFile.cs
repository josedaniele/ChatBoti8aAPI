namespace ChatBoti8aAPI.Services.Models
{
    public class GoogleDriveFile
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string MimeType { get; set; } = "";
        public DateTime? ModifiedTime { get; set; }
        public string? Md5Checksum { get; set; }

    }
}
