namespace ChatBoti8aAPI.Data.Models.TgiDto
{
public class TgiRequestDto
    {
        public string TgiAccountNumber { get; set; } = null!;
        public string TgiManagementCode { get; set; } = null!;
    }

    public class TgiPdfResult
    {
        public bool Success { get; set; }
        public byte[] PdfBytes { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }

}
