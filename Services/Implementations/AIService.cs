using ChatBotAcaciaAPI.Services.Interfaces;
using OpenAI.Chat;




namespace ChatBotAcaciaAPI.Services.Implemantions
{
    public class AIService : IAIService
    {
        private readonly ChatClient _chatClient;

        public AIService(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> GetResponseAsync(string message)
        {

            ChatCompletion completion = await _chatClient.CompleteChatAsync(
                new[]
                {
                new UserChatMessage(message)
                });

            return completion.Content.FirstOrDefault()?.Text ?? "No response";


        }
    }
}