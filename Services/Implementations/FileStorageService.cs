using ChatBotAcaciaAPI.Services.Interfaces;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class FileStorageService:IFileStorageService
    {
        private readonly IDocumentProcessorService _documentProcessorService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;

        public FileStorageService(IDocumentProcessorService documentProcessorService,
            IEmbeddingService embeddingService,
            IQdrantService qdrantService)
        {
            _documentProcessorService = documentProcessorService;
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
        }

        public async Task DeleteFileAsync(Guid enterpriseId, string fileName)
        {
            var collectionName = $"enterprise_{enterpriseId}";

            await _qdrantService.DeleteByFileNameAsync(collectionName, fileName);
        }
        
        public async Task ProcessFilesAsync(List<IFormFile> files, Guid enterpriseId)
        {

            var collectionName = $"enterprise_{enterpriseId}";
            await _qdrantService.CreateCollectionAsync(enterpriseId, 3072);

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var extension = Path.GetExtension(file.FileName).ToLower();

                if (extension == ".xlsx")
                {
                    Dictionary<string, List<string>> sections;
                    using (var stream = file.OpenReadStream())
                    {
                        sections = _documentProcessorService.GetExcelSections(stream);
                    }
                    int sectionIndex = 0;
                    foreach (var section in sections)
                    {
                        var (embeddings, chunks) = await _embeddingService.GenerateEmbeddingsForChunksAsync(section.Value);
                        for (int i = 0; i < embeddings.Count; i++)
                        {
                            var vector = embeddings[i];
                            var metadata = new Dictionary<string, object>
                            {
                                { "fileName", file.FileName },
                                { "section", section.Key },
                                { "sectionIndex", sectionIndex },
                                { "rowIndex", i+1 },
                                { "textSnippet", chunks[i] }
                            };
                            await _qdrantService.InsertEmbeddingAsync(collectionName, Guid.NewGuid().ToString(), vector, metadata);
                        }
                        sectionIndex++;
                    }
                }
                else
                {
                    Dictionary<string, string> sections;
                    using (var stream = file.OpenReadStream())
                    {
                        sections = _documentProcessorService.GetDocumentSections(stream, extension);
                    }

                    int sectionIndex = 0;
                    foreach (var section in sections)
                    {
                        var (embeddings, chunks) = await _embeddingService.GenerateEmbeddingsForChunksAsync(section.Value);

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

                            await _qdrantService.InsertEmbeddingAsync(
                                collectionName,
                                Guid.NewGuid().ToString(),
                                vector,
                                metadata
                            );
                        }

                        sectionIndex++;
                    }
                }
            }
        }
    }
}
