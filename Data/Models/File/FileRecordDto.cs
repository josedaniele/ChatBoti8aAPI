namespace ChatBoti8aAPI.Data.Models.File
{
    public class FileRecordDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public string? Md5Checksum { get; set; }
    }
}
