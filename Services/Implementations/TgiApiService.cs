using ChatBoti8aAPI.Data.Models.TgiDto;
using ChatBoti8aAPI.Services.Interfaces;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class TgiApiService : ITgiApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public TgiApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
            _httpClient.BaseAddress = new Uri(_config["ExternalApis:TgiApiBaseUrl"]!);
        }

        public async Task<TgiPdfResult> DownloadTgiPdfAsync(string accountNumber, string managementCode)
        {
            var payload = new
            {
                AccountNumber = accountNumber,
                ManagmentCode = managementCode
            };

            var response = await _httpClient.PostAsJsonAsync("api/SIAT/tgi", payload);

            if (!response.IsSuccessStatusCode)
            {
                TgiPdfResult error = await response.Content.ReadFromJsonAsync<TgiPdfResult>();

                return new TgiPdfResult
                {
                    Success = false,
                    ErrorCode = error.ErrorCode,
                    Message = error.Message
                };
            }

            byte[] pdfBytes = await response.Content.ReadAsByteArrayAsync();

            return new TgiPdfResult
            {
                Success = true,
                PdfBytes = pdfBytes
            };
        }
    }
}
