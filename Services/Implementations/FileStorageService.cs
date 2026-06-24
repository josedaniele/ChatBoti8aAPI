using ChatBoti8aAPI.Data.Models.File;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using ChatBoti8aAPI.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class FileStorageService:IFileStorageService
    {
        private readonly IDocumentProcessorService _documentProcessorService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;
        private readonly IFileRecordService _fileRecordService;
        private readonly SystemContext _context;

        public FileStorageService(IDocumentProcessorService documentProcessorService,
            IEmbeddingService embeddingService,
            IQdrantService qdrantService, IFileRecordService fileRecordService, SystemContext context)
        {
            _documentProcessorService = documentProcessorService;
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
            _fileRecordService = fileRecordService;
            _context = context;
        }

        public async Task DeleteFileAsync(Guid enterpriseId, string fileName)
        {
            var collectionName = $"enterprise_{enterpriseId}";

            await _qdrantService.DeleteByFileNameAsync(collectionName, fileName);
            await _fileRecordService.DeleteFileRecordAsync(enterpriseId, fileName);
        }

        public async Task<List<FileUploadResult>> ProcessFilesAsync(FileUploadDto files, Guid enterpriseId, List<GoogleDriveUploadedFile>? driveFiles = null, bool isSync = false)
        {
            List<FileUploadResult> results = new List<FileUploadResult>();

            List<(IFormFile File, string? Md5Checksum, DateTime? ModifiedTime)> allFiles = new List<(IFormFile File, string? Md5Checksum, DateTime? ModifiedTime)> ();
            
            allFiles.AddRange(files.Files.Select(f => (f, (string?)null, (DateTime?)null)));

            if (driveFiles != null)
                allFiles.AddRange(driveFiles.Select(f => (f.File, f.Md5Checksum, f.ModifiedTime)));

            var collectionName = $"enterprise_{enterpriseId}";
            await _qdrantService.CreateCollectionAsync(enterpriseId, 3072);

            for (int i = 0; i < allFiles.Count; i++)
            {
                var (file, md5, modifiedTime) = allFiles[i];
                bool useLayoutMode =
                    files.UseLayoutModes != null &&
                    i < files.UseLayoutModes.Count &&
                    files.UseLayoutModes[i];

                string? phoneNumber =
                    files.PhoneNumbers != null &&
                    i < files.PhoneNumbers.Count
                        ? files.PhoneNumbers[i]
                        : null;

                try
                {
                    if (file.Length == 0) continue;

                    var extension = Path.GetExtension(file.FileName).ToLower();
                    var existingRecord = await _context.FileRecords
                        .FirstOrDefaultAsync(r => r.FileName == file.FileName && r.EnterpriseId == enterpriseId);

                    if (existingRecord != null)
                    {
                        if (isSync)
                        {
                            existingRecord.Md5Checksum = md5;
                            existingRecord.UploadedAt = modifiedTime ?? DateTime.Now;
                            _context.FileRecords.Update(existingRecord);
                            await _qdrantService.DeleteByFileNameAsync(collectionName, file.FileName);
                        }
                        else
                        {
                            throw new InvalidOperationException("Archivo duplicado");
                        }
                    }
                    else
                    {
                        await _fileRecordService.CreateFileRecordAsync(file.FileName, phoneNumber, enterpriseId, modifiedTime ?? DateTime.Now);
                    }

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

                            for (int j = 0; j < embeddings.Count; j++)
                            {
                                var vector = embeddings[j];
                                var metadata = new Dictionary<string, object>
                                {
                                    { "fileName", file.FileName },
                                    { "section", section.Key },
                                    { "sectionIndex", sectionIndex },
                                    { "rowIndex", j + 1 },
                                    { "textSnippet", chunks[j] }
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
                            sections = _documentProcessorService.GetDocumentSections(stream, extension, useLayoutMode);
                        }

                        int sectionIndex = 0;
                        foreach (var section in sections)
                        {
                            var (embeddings, chunks) = await _embeddingService.GenerateEmbeddingsForChunksAsync(section.Value);

                            for (int j = 0; j < embeddings.Count; j++)
                            {
                                var vector = embeddings[j];
                                var metadata = new Dictionary<string, object>
                                {
                                    { "fileName", file.FileName },
                                    { "section", section.Key },
                                    { "sectionIndex", sectionIndex },
                                    { "chunkIndex", j },
                                    { "textSnippet", chunks[j] }
                                };

                                if (!string.IsNullOrWhiteSpace(phoneNumber))
                                    metadata.Add("phoneNumber", phoneNumber);

                                await _qdrantService.InsertEmbeddingAsync(collectionName, Guid.NewGuid().ToString(), vector, metadata);
                            }
                            sectionIndex++;
                        }
                    }
                    results.Add(new FileUploadResult
                    {
                        FileName = file.FileName,
                        Success = true,
                        Message = isSync ? "Actualizado correctamente desde Drive" : "Procesado correctamente"
                    });
                    await _context.SaveChangesAsync();
                }
                catch (InvalidOperationException)
                {
                    results.Add(new FileUploadResult
                    {
                        FileName = file.FileName,
                        Success = false,
                        Message = "Archivo duplicado"
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new FileUploadResult
                    {
                        FileName = file.FileName,
                        Success = false,
                        Message = $"Error inesperado: {ex.Message}"
                    });
                }
            }
            return results;
        }
    }
}
