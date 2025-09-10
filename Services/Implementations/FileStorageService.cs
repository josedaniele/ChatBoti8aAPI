using ChatBotAcaciaAPI.Services.Interfaces;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class FileStorageService:IFileStorageService
    {
        private readonly string _basePath;
        public FileStorageService()
        {
            _basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Uploads");
            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }
        public async Task<string> SaveFileAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(_basePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return filePath;
        }
        public async Task DeleteFileAsync(string filePath)
        {
            if (File.Exists(filePath))
                await Task.Run(() => File.Delete(filePath));
        }
        public async Task<Stream> GetFileStreamAsync(string filePath)
        {
            return await Task.FromResult(File.OpenRead(filePath));
        }

    }
}
