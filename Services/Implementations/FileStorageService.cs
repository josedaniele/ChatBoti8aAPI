using ChatBotAcaciaAPI.Services.Interfaces;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class FileStorageService:IFileStorageService
    {
        private readonly IDocumentProcessorService _documentProcessorService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;
        private readonly string _basePath;

        public FileStorageService(IDocumentProcessorService documentProcessorService,
            IEmbeddingService embeddingService,
            IQdrantService qdrantService)
        {
            _documentProcessorService = documentProcessorService;
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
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
        public async Task ProcessFilesAsync(List<IFormFile> files)
        {
            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var filePath = await SaveFileAsync(file);
                var sections = _documentProcessorService.GetDocumentSections(filePath);

                int sectionIndex = 0;
                foreach (var section in sections)
                {
                    var (embeddings, chunks) = await _embeddingService.GenerateEmbeddingsForChunksAsync(section.Value);
                    await _qdrantService.CreateCollectionAsync(embeddings[0].Length);

                    for (int i = 0; i < embeddings.Count; i++)
                    {
                        var vector = embeddings[i];
                        var metadata = new Dictionary<string, object>
                    {
                        { "fileName", file.FileName },
                        { "section", section.Key },
                        { "sectionIndex", sectionIndex },
                        { "chunkIndex", i },
                        { "textSnippet", chunks[i] }
                    };

                        await _qdrantService.InsertEmbeddingAsync(Guid.NewGuid().ToString(), vector, metadata);
                    }

                    sectionIndex++;
                }
            }
        }

    }
}
