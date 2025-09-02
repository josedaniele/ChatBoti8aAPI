using ChatBotBahiaAPI.Services.Interfaces;

namespace ChatBotBahiaAPI.Services.Implemantions
{
    public class AIService : IAIService
    {
        public async Task<string> GetResponseAsync(string message)
        {
            return $"Recibí tu mensaje: {message}";
        }
    }
}
