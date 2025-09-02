namespace ChatBotBahiaAPI.Services.Interfaces
{
    public interface IAIService
    {
        Task<string> GetResponseAsync(string message);
    }
}
