namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IAIService
    {
        Task<string> GetResponseAsync(string AccountSid, string userPrompt, string systemInstructions);
    }
}
