
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IDocumentProcessorService _documentProcessorService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;

        public UploadController(IFileStorageService fileStorageService,
            IDocumentProcessorService documentProcessorService,
            IEmbeddingService embeddingService,
            IQdrantService qdrantService)
        {
            _fileStorageService = fileStorageService;
            _documentProcessorService = documentProcessorService;
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost()]
        public async Task<IActionResult> UploadFiles([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            string fileName = file.FileName;
            var filePath = await _fileStorageService.SaveFileAsync(file);

            try
            {
                var sections = _documentProcessorService.GetDocumentSections(filePath);
                if (sections == null || sections.Count == 0)
                    return BadRequest("No se pudieron extraer secciones del archivo.");


                int sectionIndex = 0;
                foreach (var section in sections)
                {
                    string sectionTitle = section.Key;
                    string sectionText = section.Value;

                    var (embeddings, chunks) = await _embeddingService.GenerateEmbeddingsForChunksAsync(sectionText);
                    await _qdrantService.CreateCollectionAsync(embeddings[0].Length);

                    for (int i = 0; i < embeddings.Count; i++)
                    {
                        var vector = embeddings[i];
                        string snippet = chunks[i]; // snippet completo del chunk

                        var metadata = new Dictionary<string, object>
                        {   
                            { "fileName", fileName },
                            { "section", sectionTitle },
                            { "sectionIndex", sectionIndex },
                            { "chunkIndex", i },
                            { "textSnippet", snippet }
                        };

                        await _qdrantService.InsertEmbeddingAsync(Guid.NewGuid().ToString(), vector, metadata);
                    }

                    sectionIndex++;
                }
                return Ok(new { Message = "Archivo procesado y embeddings guardados."});
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}
