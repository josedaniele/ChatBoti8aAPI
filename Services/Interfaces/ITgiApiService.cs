using ChatBoti8aAPI.Data.Models.TgiDto;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface ITgiApiService
    {
        Task<TgiPdfResult> DownloadTgiPdfAsync(string accountNumber, string managementCode);
    }
}
