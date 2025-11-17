using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IFileRecordService
    {
        Task<List<FileRecordDto>> GetFilesRecordAsync(Guid enterpriseId);
        Task<FileRecord> CreateFileRecordAsync(string fileName,string phoneNumber, Guid enterpriseId);
        Task DeleteFileRecordAsync(Guid enterpriseId, string fileName);
    }
}
