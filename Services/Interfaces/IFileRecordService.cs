using ChatBoti8aAPI.Data.Entities;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IFileRecordService
    {
        Task<IEnumerable<string>> GetFilesRecordAsync(Guid enterpriseId);
        Task<FileRecord> CreateFileRecordAsync(string fileName, Guid enterpriseId);
        Task DeleteFileRecordAsync(Guid enterpriseId, string fileName);
    }
}
