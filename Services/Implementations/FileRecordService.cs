using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class FileRecordService : IFileRecordService
    {
        private readonly SystemContext _context;

        public FileRecordService(SystemContext context)
        {
            _context = context;
        }
        public async Task<List<FileRecord>> GetFilesRecordAsync(Guid enterpriseId)
        {
            List<FileRecord> files = await _context.FileRecords
                .Where(f => f.EnterpriseId == enterpriseId)
                .ToListAsync();
            return files;
        }
        public async Task<FileRecord> CreateFileRecordAsync(string fileName, Guid enterpriseId)
        {
            if (await _context.FileRecords.AnyAsync(f => f.EnterpriseId == enterpriseId && f.FileName == fileName))
            {
                throw new InvalidOperationException($"Ya existe un registro de archivo con el nombre {fileName} para la empresa {enterpriseId}");
            }
            var fileRecord = new FileRecord
            {
                FileName = fileName,
                EnterpriseId = enterpriseId,
            };
            _context.FileRecords.Add(fileRecord);
            return fileRecord;
        }
        public async Task DeleteFileRecordAsync(Guid enterpriseId, string fileName)
        {
            FileRecord? fileRecord = await _context.FileRecords
                .FirstOrDefaultAsync(f => f.EnterpriseId == enterpriseId && f.FileName == fileName);
            if (fileRecord != null)
            {
                _context.FileRecords.Remove(fileRecord);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"No se encontró un registro de archivo con el nombre {fileName} para la empresa {enterpriseId}");
            }
        }
    }
}
