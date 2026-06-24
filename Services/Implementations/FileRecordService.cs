using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.File;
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
        public async Task<List<FileRecordDto>> GetFilesRecordAsync(Guid enterpriseId)
        {
            return await _context.FileRecords
                .Where(f => f.EnterpriseId == enterpriseId)
                .Select(f => new FileRecordDto
                {
                    FileName = f.FileName,
                    UploadedAt = f.UploadedAt,
                    Md5Checksum = f.Md5Checksum,
                    PhoneNumber = f.PhoneNumber,
                    UserName = f.WspUser != null
                        ? $"{f.WspUser.Name} {f.WspUser.LastName}".Trim()
                        : null
                }).ToListAsync();
        }
        public async Task<FileRecord> CreateFileRecordAsync(string fileName,string phoneNumber, Guid enterpriseId, DateTime uploadedAt)
        {
            if (await _context.FileRecords.AnyAsync(f => f.EnterpriseId == enterpriseId && f.FileName == fileName))
            {
                throw new InvalidOperationException($"Ya existe un registro de archivo con el nombre {fileName} para la empresa {enterpriseId}");
            }
            FileRecord fileRecord = new FileRecord
            {
                FileName = fileName,
                EnterpriseId = enterpriseId,
                UploadedAt = uploadedAt
            };
            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                fileRecord.PhoneNumber = phoneNumber;
            }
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
